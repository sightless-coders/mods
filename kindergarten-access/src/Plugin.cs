using System.Collections;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace KindergartenAccess
{
    [BepInPlugin("sightlesscoders.kindergartenaccess", "Kindergarten Access", "0.2.0")]
    public class Plugin : BaseUnityPlugin
    {
        private ConfigEntry<bool> speechEnabled;
        private ConfigEntry<int> stableMs;
        private ConfigEntry<int> maxPerScan;
        private ConfigEntry<int> scanIntervalMs;
        private ConfigEntry<string> ignore;
        private ConfigEntry<KeyCode> readScreenKey;
        private ConfigEntry<KeyCode> repeatKey;
        private ConfigEntry<KeyCode> stopKey;
        private ConfigEntry<KeyCode> toggleKey;
        private ConfigEntry<bool> speakSelection;

        private ScreenTextQueue queue;
        private SelectionWatcher selection;
        private readonly HashSet<string> seen = new HashSet<string>();
        private readonly List<string> gone = new List<string>();
        private string lastLine = "";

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

            speakSelection = Config.Bind("Speech", "Say the selected menu item", true,
                "Says the item you have moved to in a menu, with its position. Off leaves the reader "
                + "saying only what is drawn on the screen.");

            readScreenKey = Config.Bind("Keys", "Read the whole screen", KeyCode.F7, "");
            repeatKey = Config.Bind("Keys", "Say the last line again", KeyCode.F8, "");
            stopKey = Config.Bind("Keys", "Stop speaking", KeyCode.F9, "");
            toggleKey = Config.Bind("Keys", "Mute or unmute", KeyCode.F10, "");

            queue = new ScreenTextQueue(stableMs.Value / 1000.0);

            Speaker.Initialize(delegate (string message, bool interrupt) { Logger.LogInfo(message); });
            selection = new SelectionWatcher(delegate (string message) { Logger.LogInfo(message); });
            Logger.LogInfo("Kindergarten Access loaded. Speech through " + Speaker.Mode + ".");

            StartCoroutine(Look());
        }

        private IEnumerator Look()
        {
            while (true)
            {
                try
                {
                    Scan();
                }
                catch (System.Exception error)
                {
                    Logger.LogError("scan failed: " + error);
                }

                yield return new WaitForSeconds(scanIntervalMs.Value / 1000f);
            }
        }

        private void Scan()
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

            seen.Clear();
            foreach (var line in lines)
            {
                seen.Add(line.Key);
                queue.Observe(line.Key, line.Text, now);
            }

            gone.Clear();
            foreach (var line in queue.Snapshot())
            {
                if (!seen.Contains(line.Key))
                {
                    gone.Add(line.Key);
                }
            }
            foreach (var key in gone)
            {
                queue.Forget(key);
            }

            if (!speechEnabled.Value)
            {
                return;
            }

            foreach (var line in queue.Take(now, maxPerScan.Value))
            {
                lastLine = line.Text;
                Speaker.Speak(line.Text, true);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(readScreenKey.Value))
            {
                ReadScreen();
            }
            if (Input.GetKeyDown(repeatKey.Value) && lastLine.Length > 0)
            {
                Speaker.Speak(lastLine, true);
            }
            if (Input.GetKeyDown(stopKey.Value))
            {
                Speaker.Speak(" ", true);
            }
            if (Input.GetKeyDown(toggleKey.Value))
            {
                speechEnabled.Value = !speechEnabled.Value;
                Speaker.Speak(speechEnabled.Value ? "Speech on." : "Speech off.", true);
            }

            // A menu does not change its text as the highlight moves, so the scanner above has
            // nothing new to say. The selection is what moved, and that is what gets said.
            if (speakSelection.Value)
            {
                var item = selection.Poll(Time.realtimeSinceStartup);
                if (item.Length > 0)
                {
                    lastLine = item;
                    Speaker.Speak(item, true);
                }
            }
        }

        private void ReadScreen()
        {
            var lines = ScreenScanner.Collect();
            if (lines.Count == 0)
            {
                Speaker.Speak("Nothing on screen.", true);
                return;
            }

            var text = new System.Text.StringBuilder();
            foreach (var line in lines)
            {
                if (text.Length > 0)
                {
                    text.Append(". ");
                }
                text.Append(line.Text);
            }

            lastLine = text.ToString();
            Speaker.Speak(lastLine, true);
        }
    }
}
