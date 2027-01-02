using System.Collections;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kindergarten1Access
{
    /// <summary>
    /// A keyboard mode for Kindergarten 1, with the same screen reader as our other Unity mods on
    /// top of it. The game has no keyboard controls of its own, so this plugin gives the player a
    /// cursor that moves between the things on screen, says what each one is, and presses the one
    /// they pick.
    ///
    /// It is built from what the scene contains, not from the game's code: it looks for both of the
    /// ways a Unity game can make something clickable and uses whichever this game actually has.
    /// </summary>
    [BepInPlugin("sightlesscoders.kindergarten1access", "Kindergarten 1 Access", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        private ConfigEntry<bool> speechEnabled;
        private ConfigEntry<bool> realMouse;
        private ConfigEntry<int> stableMs;
        private ConfigEntry<int> maxPerScan;
        private ConfigEntry<int> scanIntervalMs;
        private ConfigEntry<string> ignore;

        private ConfigEntry<KeyCode> leftKey;
        private ConfigEntry<KeyCode> rightKey;
        private ConfigEntry<KeyCode> upKey;
        private ConfigEntry<KeyCode> downKey;
        private ConfigEntry<KeyCode> activateKey;
        private ConfigEntry<KeyCode> nextKey;
        private ConfigEntry<KeyCode> rescanKey;
        private ConfigEntry<KeyCode> whereKey;
        private ConfigEntry<KeyCode> readScreenKey;
        private ConfigEntry<KeyCode> repeatKey;
        private ConfigEntry<KeyCode> stopKey;
        private ConfigEntry<KeyCode> toggleKey;

        private ScreenTextQueue queue;
        private readonly HashSet<string> seen = new HashSet<string>();
        private string lastLine = "";

        private ProbeResult probe;
        private int index = -1;
        private string sceneName = "";
        private bool announced;

        private void Awake()
        {
            speechEnabled = Config.Bind("Speech", "Speak the game", true,
                "Off mutes the reader without unloading it.");
            stableMs = Config.Bind("Speech", "Wait before speaking (ms)", 350,
                "How long a line has to stop changing before it is said. Dialogue is typed one letter at a time.");
            maxPerScan = Config.Bind("Speech", "Lines per scan", 3,
                "How many new lines can be said each time the screen is looked at.");
            scanIntervalMs = Config.Bind("Speech", "Look at the screen every (ms)", 200, "");
            ignore = Config.Bind("Speech", "Ignore text containing", "",
                "Semicolon separated. Any text containing one of these is never spoken, for quieting a noisy label.");

            realMouse = Config.Bind("Keyboard mode", "Use the real mouse when a thing has no click handler", false,
                "Some games hit-test the mouse themselves, and a real click is the only way in. It moves the "
                + "cursor, so it is off until someone turns it on deliberately: with it off, a press that "
                + "needs it says it was refused instead of clicking something nobody picked.");

            leftKey = Config.Bind("Keys", "Move left", KeyCode.LeftArrow, "");
            rightKey = Config.Bind("Keys", "Move right", KeyCode.RightArrow, "");
            upKey = Config.Bind("Keys", "Move up", KeyCode.UpArrow, "");
            downKey = Config.Bind("Keys", "Move down", KeyCode.DownArrow, "");
            activateKey = Config.Bind("Keys", "Press the thing you are on", KeyCode.Return, "");
            nextKey = Config.Bind("Keys", "Next thing, in reading order", KeyCode.Tab, "");
            rescanKey = Config.Bind("Keys", "Look for things to press again", KeyCode.F5, "");
            whereKey = Config.Bind("Keys", "Say where you are and what was found", KeyCode.F6, "");
            readScreenKey = Config.Bind("Keys", "Read the whole screen", KeyCode.F7, "");
            repeatKey = Config.Bind("Keys", "Say the last line again", KeyCode.F8, "");
            stopKey = Config.Bind("Keys", "Stop speaking", KeyCode.F9, "");
            toggleKey = Config.Bind("Keys", "Mute or unmute", KeyCode.F10, "");

            queue = new ScreenTextQueue(stableMs.Value / 1000.0);

            Speaker.Initialize(delegate (string message, bool interrupt) { Logger.LogInfo(message); });
            Logger.LogInfo("Kindergarten 1 Access loaded. Speech through " + Speaker.Mode + ".");

            StartCoroutine(Look());
        }

        private IEnumerator Look()
        {
            while (true)
            {
                try
                {
                    Scan(false);
                    FollowScene();
                }
                catch (System.Exception error)
                {
                    Logger.LogError("scan failed: " + error);
                }

                yield return new WaitForSeconds(scanIntervalMs.Value / 1000f);
            }
        }

        private void Update()
        {
            try
            {
                Keys();
            }
            catch (System.Exception error)
            {
                Logger.LogError("key handling failed: " + error);
            }
        }

        private void Keys()
        {
            if (Input.GetKeyDown(leftKey.Value)) Move(Direction.Left);
            if (Input.GetKeyDown(rightKey.Value)) Move(Direction.Right);
            if (Input.GetKeyDown(upKey.Value)) Move(Direction.Up);
            if (Input.GetKeyDown(downKey.Value)) Move(Direction.Down);

            if (Input.GetKeyDown(nextKey.Value)) Cycle(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? -1 : 1);
            if (Input.GetKeyDown(activateKey.Value) || Input.GetKeyDown(KeyCode.KeypadEnter)) Activate();

            if (Input.GetKeyDown(rescanKey.Value))
            {
                Rebuild(true);
            }

            if (Input.GetKeyDown(whereKey.Value))
            {
                if (probe == null)
                {
                    Rebuild(true);
                }
                Speak(probe == null ? "Nothing found to press." : probe.Summary(), true);
                if (index >= 0 && probe != null && index < probe.Targets.Count)
                {
                    Speak(TargetOrder.Describe(probe.Targets[index], index, probe.Targets.Count), false);
                }
            }

            if (Input.GetKeyDown(readScreenKey.Value)) ReadScreen();
            if (Input.GetKeyDown(repeatKey.Value) && lastLine.Length > 0) Speaker.Speak(lastLine, true);
            if (Input.GetKeyDown(stopKey.Value)) Speaker.Speak("", true);
            if (Input.GetKeyDown(toggleKey.Value))
            {
                speechEnabled.Value = !speechEnabled.Value;
                Speak(speechEnabled.Value ? "Speech on." : "Speech off.", true);
            }
        }

        private void FollowScene()
        {
            string active;
            try
            {
                active = SceneManager.GetActiveScene().name;
            }
            catch (System.Exception)
            {
                return;
            }

            if (active == sceneName)
            {
                return;
            }

            sceneName = active;
            Rebuild(false);
        }

        private void Rebuild(bool say)
        {
            var found = TargetCollector.Collect();
            string keep = index >= 0 && probe != null && index < probe.Targets.Count ? probe.Targets[index].Key : null;

            probe = found;
            index = TargetOrder.RestoreIndex(found.Targets, keep, index);

            Logger.LogInfo(found.Summary());

            if (found.Targets.Count == 0)
            {
                // Not a success with nothing in it: this screen cannot be reached this way, and the
                // log has to say so in words a tester can act on.
                string nothing = "Found nothing to press on this screen: no interface clickables, no "
                    + "clickable objects and no plain colliders. This plugin cannot reach this screen's "
                    + "input; send BepInEx\\LogOutput.log and say what screen you were on.";
                Logger.LogWarning(nothing);
                if (say || !announced)
                {
                    announced = true;
                    Speak("Found nothing to press on this screen.", true);
                }
                return;
            }

            Logger.LogInfo("Scene " + (string.IsNullOrEmpty(sceneName) ? "(start)" : sceneName)
                + ": " + Names(found.Targets));

            if (say || !announced)
            {
                announced = true;
                Speak(found.Summary(), true);
            }
        }

        private static string Names(List<ClickTarget> targets)
        {
            var parts = new List<string>();
            for (int i = 0; i < targets.Count && i < 40; i++)
            {
                parts.Add((i + 1) + ". " + (targets[i].Label ?? "") + " [" + targets[i].Kind + "]");
            }
            return parts.Count == 0 ? "nothing to press" : string.Join(" | ", parts.ToArray());
        }

        private void Move(Direction direction)
        {
            if (probe == null || probe.Targets.Count == 0)
            {
                Rebuild(false);
            }
            if (probe == null || probe.Targets.Count == 0)
            {
                Speak("Nothing to press here.", true);
                return;
            }

            int next = TargetOrder.Next(probe.Targets, index, direction);
            if (next == index)
            {
                return;
            }

            index = next;
            Speak(TargetOrder.Describe(probe.Targets[index], index, probe.Targets.Count), true);
        }

        private void Cycle(int step)
        {
            if (probe == null || probe.Targets.Count == 0)
            {
                Rebuild(false);
            }
            if (probe == null || probe.Targets.Count == 0)
            {
                Speak("Nothing to press here.", true);
                return;
            }

            int count = probe.Targets.Count;
            index = ((index + step) % count + count) % count;
            Speak(TargetOrder.Describe(probe.Targets[index], index, probe.Targets.Count), true);
        }

        private void Activate()
        {
            if (probe == null || index < 0 || index >= probe.Targets.Count)
            {
                Speak("Nothing is selected.", true);
                return;
            }

            var target = probe.Targets[index];
            string how;
            bool pressed = ClickInvoker.Activate(target, realMouse.Value, Logger.LogInfo, out how);
            Logger.LogInfo("Pressed " + target.Label + " via " + how + (pressed ? "" : " (did not run)"));

            // The scene usually changes under us. Look again at once, so the next key press is not
            // aimed at something that has gone.
            StartCoroutine(RebuildSoon());
        }

        private IEnumerator RebuildSoon()
        {
            yield return new WaitForSeconds(0.4f);
            Rebuild(false);
        }

        private void ReadScreen()
        {
            Scan(true);
        }

        private void Scan(bool everything)
        {
            var lines = ScreenScanner.Collect();
            double now = Time.realtimeSinceStartup;

            queue.IgnoredPhrases.Clear();
            foreach (var phrase in ignore.Value.Split(';'))
            {
                var trimmed = phrase.Trim();
                if (trimmed.Length > 0)
                {
                    queue.IgnoredPhrases.Add(trimmed);
                }
            }

            foreach (var line in lines)
            {
                queue.Observe(line.Key, line.Text, now);
            }

            var present = new HashSet<string>();
            foreach (var line in lines)
            {
                present.Add(line.Key);
            }
            foreach (var known in queue.Snapshot())
            {
                if (!present.Contains(known.Key))
                {
                    queue.Forget(known.Key);
                }
            }

            if (!speechEnabled.Value)
            {
                return;
            }

            if (everything)
            {
                queue.ResetSpoken();
                bool first = true;
                foreach (var line in queue.Take(now, 40))
                {
                    Speaker.Speak(line.Text, first);
                    first = false;
                    lastLine = line.Text;
                }
                if (first)
                {
                    Speaker.Speak("Nothing on screen.", true);
                }
                return;
            }

            foreach (var line in queue.Take(now, maxPerScan.Value))
            {
                Speaker.Speak(line.Text, false);
                lastLine = line.Text;
            }
        }

        private void Speak(string text, bool interrupt)
        {
            if (!speechEnabled.Value || string.IsNullOrEmpty(text))
            {
                return;
            }
            Speaker.Speak(text, interrupt);
            lastLine = text;
        }
    }
}
