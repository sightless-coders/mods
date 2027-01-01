// UminekoReader - speech companion for the Umineko access mod.
//
// Tails the event log the patched engine writes (umineko-a11y.jsonl) and speaks
// each page of text, the speaker's name and the choice menu. It never touches
// the game: no input injection, no screen reading, no overlay.
//
// Speech backends, in order: NVDA (nvdaControllerClient, via Nvda.cs, copied
// from Nornageste-mh/Framework, MIT) then Windows SAPI (System.Speech).
//
// Global hotkeys (work while the game has focus):
//   Alt+B  repeat the last line
//   Alt+E  stop speech
//   Alt+I  toggle narration-only (skip dialogue that the game already voices)
//   Alt+U  line by line
//   Alt+G  quit the reader
//
// Not Ctrl: the game treats a Ctrl keydown as "skip this page" and acts on it
// the moment the key goes down, before any chord completes, so a Ctrl chord
// fast-forwards the dialogue every time it is pressed. A tester on the
// Question Arcs reported exactly that, and 0.39 moved the keys to Alt.
//
// Alt alone was not enough either. The engine ignores the Alt key but it reads
// the LETTER: s turns its skip mode on, l advances the page, n moves a menu
// cursor, q is the quit dialog. An Alt chord is invisible to the game only
// while Windows swallows the letter for us, and RegisterHotKey fails silently,
// so a key the system refused became a game key. These five, b, e, g, i and u,
// are letters the engine never reads at all: a refused registration now costs
// the reader a key and nothing else.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Text;
using System.Threading;

namespace UminekoReader
{
    internal static class Speech
    {
        static readonly SpeechSynthesizer sapi = new SpeechSynthesizer();
        static bool useNvda;
        // 0.46: line by line is what a page should sound like, so it is on unless a player turns it
        // off. Narration only stays off: it is the narrower reading, and a player who wants it turns
        // it on. Both are overridden by umineko-reader-settings.txt, which is written only when a
        // player changes one of them, so anyone who has already chosen keeps their choice.
        public static bool NarrationOnly;
        public static bool LineByLine = true;

        public static void Init()
        {
            Nvda.Probe();
            useNvda = Nvda.TestRunning();
            if (!useNvda)
            {
                sapi.SetOutputToDefaultAudioDevice();
                sapi.Rate = 1;
            }
        }

        // Which voice Init picked, in the words the reader says aloud. Nothing
        // recorded this before: a run whose menus came out of the Windows voice
        // looked exactly like an NVDA run in the log.
        public static string VoiceName
        {
            get { return useNvda ? "NVDA" : "the Windows voice, NVDA not found"; }
        }

        public static void Speak(string text, bool interrupt)
        {
            if (string.IsNullOrEmpty(text)) return;
            Program.Diag("speak: " + text);
            // A machine with no audio device, or a broken voice, must not take the
            // reader down with it: the log still says what should have been said.
            try
            {
                if (useNvda) Nvda.Speak(text, interrupt);
                else
                {
                    if (interrupt) sapi.SpeakAsyncCancelAll();
                    sapi.SpeakAsync(text);
                }
            }
            catch (Exception e)
            {
                Program.Diag("speech failed: " + e.Message);
            }
        }

        public static void Stop()
        {
            if (useNvda) Nvda.Stop();
            else sapi.SpeakAsyncCancelAll();
        }
    }

    internal static class Program
    {
        static string logPath = "umineko-a11y.jsonl";

        // The reader writes its own log, always, next to the exe. It is the
        // only way to tell a reader that is waiting from a reader that never
        // started: the game's jsonl says nothing about this process.
        static readonly string exeDir = AppDomain.CurrentDomain.BaseDirectory;
        static readonly string diagPath = Path.Combine(exeDir, "UminekoReader.log");

        // The two reading settings live next to the reader, one line each, so a
        // player can read and edit them in any text editor and deleting the file
        // puts both back to off. They are written when they change and read at
        // start: someone who wants line by line wants it every session, and a
        // setting that forgets itself is worse than no setting.
        static readonly string settingsPath = Path.Combine(exeDir, "umineko-reader-settings.txt");
        static readonly object diagLock = new object();

        internal static void Diag(string message)
        {
            try
            {
                lock (diagLock)
                    File.AppendAllText(diagPath,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + message + "\r\n");
            }
            catch { }
        }
        static bool announceMusic;
        static string lastSpoken = "";
        static long lastSerial = -1;
        static bool stateMode;
        static bool logGiven;
        static string lastSpeaker = "";
        // 0.31: the fragments of one sentence, held until the sentence is whole.
        static readonly StringBuilder pendingSay = new StringBuilder();
        static string pendingSpk = "";
        /* 0.47: whether the page this sentence belongs to was voiced. A line-by-line
           read sees the lines before the page record for them, so the page's flag
           arrives on the lines themselves from a 0.47 engine. An older engine does
           not send it and the page record's flag is used, as before. */
        static bool pendingVoiced = false;
        /* True when the line itself carried the flag, which is what lets a line with
           no speaker on it still be skipped: the engine names the speaker on the
           first fragment of a page, and a later fragment of a voiced page has an
           empty name but is still voiced. */
        static bool pendingVoicedKnown = false;
        static string lastScreen = "";
        // The named buttons of the screen on show, in order: the save and load
        // slots are numbered from this, so a page button is not counted as one.
        static List<string> lastButtons = new List<string>();
        static string lastFocus = "";
        static string lastLine = "";
        // The place the picture is in, and a place change not yet said. The cue
        // waits for the next thing the reader says, so it lands in a pause.
        static int quitAskedAt = int.MinValue / 2;
        // The page on screen: who is speaking, and whether the game voiced it.
        // A page record carries both; the drawn-line fragments a line-by-line
        // read uses carry the name only on their first fragment, so they take
        // it from here.
        static string pageSpeaker = "";
        static bool pageVoiced = false;
        static string lastPlace = "";
        static string pendingPlace = "";

        const int MOD_ALT = 0x1;
        const int WM_HOTKEY = 0x0312;
        const int VK_B = 0x42, VK_E = 0x45, VK_I = 0x49, VK_U = 0x55, VK_G = 0x47;

        [DllImport("user32.dll")]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        [DllImport("user32.dll")]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")]
        static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);
        [StructLayout(LayoutKind.Sequential)]
        struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int x; public int y; }

        static void Main(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--log" && i + 1 < args.Length) { logPath = args[i + 1]; logGiven = true; }
                else if (args[i] == "--narration-only") Speech.NarrationOnly = true;
                else if (args[i] == "--announce-music") announceMusic = true;
            }

            LoadSettings();

            Diag("reader start");
            Diag("exe folder: " + exeDir);
            Diag("working directory: " + Directory.GetCurrentDirectory());
            Diag("arguments: " + string.Join(" ", args));
            Diag("runtime: .NET " + Environment.Version + ", " + Environment.OSVersion);
            // 0.33: the mode, written where the runtime and the exe folder are.
            // Without it a log cannot say whether a run exercised line by line,
            // and a whole-page run was read as if it had.
            Diag("mode: " + (Speech.LineByLine ? "line by line" : "whole page")
                 + ", narration only " + (Speech.NarrationOnly ? "on" : "off"));

            if (!logGiven)
            {
                // The game and this reader sit in the same folder, so the log the
                // engine writes is next to this exe, not next to whatever folder
                // the reader was started in. A shortcut with its own "Start in"
                // used to point the reader at the wrong place.
                string beside = Path.Combine(exeDir, "umineko-a11y.jsonl");
                if (File.Exists(beside) || !File.Exists(logPath)) logPath = beside;
            }

            if (!logGiven && !File.Exists(logPath))
            {
                // The Fata Morgana bridge writes to %APPDATA%; find it without
                // making the player pass a path.
                string fata = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "FataA11y-current.txt");
                if (File.Exists(fata)) { logPath = fata; Diag("using the Fata Morgana log: " + fata); }
            }

            try
            {
                Speech.Init();
            }
            catch (Exception e)
            {
                Diag("speech failed: " + e);
            }

            Console.WriteLine("Reader. Log: " + Path.GetFullPath(logPath));
            Diag("watching: " + Path.GetFullPath(logPath) + " exists=" + File.Exists(logPath));

            // One line, said aloud and written to the log, naming the voice. It is
            // read off the choice Init already made, so it costs no second probe
            // and nothing waits on it; a machine whose speech failed still gets
            // the line in the log, which is where a missing NVDA has to show up.
            string ready = "Umineko reader ready, speaking through " + Speech.VoiceName + ".";
            if (!File.Exists(logPath))
                ready = "Umineko reader ready, speaking through " + Speech.VoiceName +
                        ". No log file yet: " + Path.GetFileName(logPath) + ".";
            // A setting that is already on should say so at start, or a player who
            // left it on hears a different reader and does not know why.
            if (Speech.LineByLine) ready += " Line by line.";
            if (Speech.NarrationOnly) ready += " Narration only.";
            Diag(ready);
            Speech.Speak(ready, true);

            var tail = new Thread(TailLoop) { IsBackground = true };
            tail.Start();

            /* Every registration is checked. A silent failure is what let the
               Ctrl chords go wrong for two builds and then the Alt ones: with
               no hotkey taken, the letter went to the game instead. The keys
               are letters the engine never reads, so a refusal now costs only
               the reader's key, and the player is told which one at start. */
            string[] hotkeyNames = { "Alt+B", "Alt+E", "Alt+I", "Alt+G", "Alt+U" };
            int[] hotkeyCodes = { VK_B, VK_E, VK_I, VK_G, VK_U };
            var refused = new List<string>();
            for (int i = 0; i < hotkeyCodes.Length; i++)
                if (!RegisterHotKey(IntPtr.Zero, i + 1, MOD_ALT, hotkeyCodes[i]))
                    refused.Add(hotkeyNames[i]);
            if (refused.Count > 0)
            {
                string names = string.Join(", ", refused.ToArray());
                Diag("hotkeys refused: " + names);
                Speech.Speak("The reader could not take " + names
                             + ". Another program is using "
                             + (refused.Count == 1 ? "that key" : "those keys") + ".",
                             false);
            }
            else
            {
                Diag("hotkeys: " + string.Join(", ", hotkeyNames) + " all taken");
            }

            MSG msg;
            while (GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
            {
                if (msg.message != WM_HOTKEY) continue;
                int id = msg.wParam.ToInt32();
                /* Every key is written down as it arrives. 0.39's logs could not
                   say whether a reader key had been pressed at all, which is why
                   one evening went on guessing which of three faults it was. */
                if (id == 1 && lastSpoken.Length > 0)
                {
                    Diag("hotkey: Alt+B, say the last line again");
                    Speech.Speak(lastSpoken, true);
                }
                else if (id == 2)
                {
                    Diag("hotkey: Alt+E, stop speaking");
                    Speech.Stop();
                }
                else if (id == 3)
                {
                    Diag("hotkey: Alt+I, narration only");
                    Speech.NarrationOnly = !Speech.NarrationOnly;
                    SaveSettings();
                    Speech.Speak(Speech.NarrationOnly ? "Narration only" : "Reading everything", true);
                }
                else if (id == 5)
                {
                    Diag("hotkey: Alt+U, line by line");
                    Speech.LineByLine = !Speech.LineByLine;
                    SaveSettings();
                    Speech.Speak(Speech.LineByLine ? "Line by line" : "Whole page", true);
                }
                else if (id == 4)
                {
                    /* 0.43: quitting is not something to do by accident. A tester
                       pressed it once, the reader vanished, and every key went
                       dead with no way back but restarting it by hand. It asks
                       first, and only a second press within a few seconds does
                       it. */
                    if (Environment.TickCount - quitAskedAt < 0 || Environment.TickCount - quitAskedAt > 5000)
                    {
                        quitAskedAt = Environment.TickCount;
                        Diag("hotkey: Alt+G, asking before quitting");
                        Speech.Speak("Press Alt+G again to stop the reader.", true);
                    }
                    else
                    {
                        Diag("hotkey: Alt+G, quitting");
                        Speech.Speak("Reader stopped.", true);
                        break;
                    }
                }
            }

            UnregisterHotKey(IntPtr.Zero, 1);
            UnregisterHotKey(IntPtr.Zero, 2);
            UnregisterHotKey(IntPtr.Zero, 3);
            UnregisterHotKey(IntPtr.Zero, 4);
            UnregisterHotKey(IntPtr.Zero, 5);
        }

        // What is already in the log, by record type, so a log full of diagnostics and
        // no pages reads differently from a log that was never written. Returns true
        // when the file already holds at least one page.
        static bool Summarise(FileStream fs)
        {
            bool pages = false;
            try
            {
                fs.Seek(0, SeekOrigin.Begin);
                using (var sr = new StreamReader(fs, Encoding.UTF8, true, 4096, true))
                {
                    var counts = new Dictionary<string, int>();
                    int total = 0;
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        total++;
                        string t = Field(line, "t");
                        if (t.Length == 0) t = "unknown";
                        if (t == "line") pages = true;
                        counts[t] = counts.ContainsKey(t) ? counts[t] + 1 : 1;
                    }
                    var parts = new List<string>();
                    foreach (var kv in counts) parts.Add(kv.Key + "=" + kv.Value);
                    Diag("already in the log: " + total + " lines (" + string.Join(", ", parts.ToArray()) + ")");
                }
            }
            catch (Exception e)
            {
                Diag("could not read the log to summarise it: " + e.Message);
            }
            finally
            {
                try { fs.Seek(0, SeekOrigin.Begin); } catch { }
            }
            return pages;
        }

        static void TailLoop()
        {
            long pos = 0;
            bool started = false;
            bool skipToEnd = false;
            bool modeDecided = false;
            bool saidMissing = false;
            bool saidAppeared = false;
            DateTime lastBeat = DateTime.UtcNow;
            while (true)
            {
                try
                {
                    if (!File.Exists(logPath))
                    {
                        if (!saidMissing)
                        {
                            saidMissing = true;
                            Diag("no log file yet at " + Path.GetFullPath(logPath));
                        }
                        if ((DateTime.UtcNow - lastBeat).TotalSeconds > 60)
                        {
                            lastBeat = DateTime.UtcNow;
                            Diag("still waiting for the log file");
                        }
                        Thread.Sleep(500);
                        continue;
                    }
                    if (!saidAppeared)
                    {
                        saidAppeared = true;
                        Diag("log file appeared, " + new FileInfo(logPath).Length + " bytes");
                    }
                    if (!modeDecided)
                    {
                        stateMode = PeekFirstLine(logPath) == "FATA1";
                        modeDecided = true;
                        Diag("log format: " + (stateMode ? "state file (FATA1)" : "one JSON object per line"));
                    }
                    if (stateMode)
                    {
                        PollState();
                    }
                    else
                    {
                        using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            if (pos > fs.Length) { pos = 0; skipToEnd = true; Diag("log got shorter, reading it again"); }
                            // Start at the end once, not on every pass. This used to run
                            // whenever pos was 0, which is what it is while the log is
                            // empty: the reader then re-skipped to the end sixty times a
                            // second, said "no pages in it yet" every time, and swallowed
                            // whatever arrived in between. A player who starts the reader
                            // before the game heard that line over and over and lost the
                            // first page.
                            if (pos == 0 && (skipToEnd || !started))
                            {
                                skipToEnd = false;
                                started = true;
                                // The pages already on screen are not replayed. But say what
                                // is in the file, because a log that already holds pages is a
                                // different report from an empty one.
                                bool pages = Summarise(fs);
                                pos = fs.Length;
                                Diag("starting at the end of the log, skipping " + pos + " bytes");
                                // 0.32: said only in the log, never out loud. It was
                                // noise at the start of every run, and it cost the
                                // player a line of attention to learn nothing.
                                if (!pages)
                                    Diag("the log has no pages in it yet, saying nothing");
                            }
                            pos = Tail.ReadPass(fs, pos, delegate(string line)
                            {
                                // One bad line must not stop the reader. An exception from
                                // here used to escape ReadPass before it returned the new
                                // position, so the same line was read again on the next pass
                                // for ever: one malformed record and every page after it was
                                // lost, silently.
                                try
                                {
                                    Diag("read: " + (line.Length > 300 ? line.Substring(0, 300) : line));
                                    Handle(line);
                                }
                                catch (Exception e)
                                {
                                    Diag("skipped a line the reader could not read: " + e.Message);
                                }
                            });
                        }
                    }
                    if ((DateTime.UtcNow - lastBeat).TotalSeconds > 60)
                    {
                        lastBeat = DateTime.UtcNow;
                        Diag("alive, read up to " + pos + " of " + new FileInfo(logPath).Length);
                    }
                }
                catch (IOException e)
                {
                    Diag("cannot read the log: " + e.Message);
                    Thread.Sleep(500);
                }
                catch (UnauthorizedAccessException e)
                {
                    Diag("not allowed to read the log: " + e.Message);
                    Thread.Sleep(500);
                }
                catch (Exception e)
                {
                    Diag("unexpected error: " + e);
                    Thread.Sleep(1000);
                }
                Thread.Sleep(stateMode ? 120 : 60);
            }
        }

        static string PeekFirstLine(string path)
        {
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sr = new StreamReader(fs, Encoding.UTF8))
                    return (sr.ReadLine() ?? "").Trim();
            }
            catch { return ""; }
        }

        // The Fata Morgana bridge rewrites one small state file: a header, a
        // serial, the records, and an END line. A file without END is a write
        // in progress and is ignored until it is whole.
        static void PollState()
        {
            string text;
            using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs, Encoding.UTF8))
                text = sr.ReadToEnd();
            var lines = text.Replace("\r", "").Split('\n');
            int end = -1;
            for (int i = lines.Length - 1; i >= 0; i--)
                if (lines[i].Trim() == "END") { end = i; break; }
            if (end < 3 || lines[0].Trim() != "FATA1") return;
            long serial;
            if (!long.TryParse(lines[1].Trim(), out serial)) return;
            if (serial == lastSerial) return;
            lastSerial = serial;
            var choices = new List<string>();
            for (int i = 2; i < end; i++)
            {
                string rec = lines[i];
                if (rec.Length == 0) continue;
                int tab = rec.IndexOf('\t');
                if (tab < 0) continue;
                string kind = rec.Substring(0, tab);
                string rest = rec.Substring(tab + 1);
                if (kind == "line")
                {
                    int tab2 = rest.IndexOf('\t');
                    if (tab2 < 0) continue;
                    SayLine(rest.Substring(0, tab2), rest.Substring(tab2 + 1));
                }
                else if (kind == "choice")
                {
                    choices.Add(Unescape(rest));
                }
                else if (kind == "menu")
                {
                    lastSpoken = "Menu: " + Unescape(rest);
                    Speech.Speak(lastSpoken, false);
                }
            }
            for (int i = 0; i < choices.Count; i++)
            {
                lastSpoken = "Choice " + (i + 1) + " of " + choices.Count + ": " + choices[i];
                Speech.Speak(lastSpoken, i == 0);
            }
        }

        // The place the picture is in, as words, or nothing at all.
        //
        // The art is the one thing the game never says out loud. The engine
        // reports each background as it changes, and this decides whether there
        // is anything worth saying about it.
        //
        // The place is the FOLDER, not the file: bmp\background\airport\ holds
        // four pictures of one airport from four angles. The file names on the
        // Question Arcs are air_in1a.png and mlib_1ar.png, which carry digits and
        // cannot be said as words, which is why 0.34 to 0.40 announced "Scene: a
        // new scene" every time the player walked into a room.
        //
        // A folder is named only when it is in the table below. The table grows
        // by asking a player what was happening when a name came up, never by
        // guessing from the id: a description that is wrong is worse than none,
        // and the raw name is always in the log for us.
        static string PlaceName(string file)
        {
            if (file.Length == 0) return "";
            string path = file;
            // The engine prefixes a background with its effect code, ":b;".
            if (path.StartsWith(":", StringComparison.Ordinal))
            {
                int semi = path.IndexOf(';');
                if (semi >= 0 && semi + 1 < path.Length) path = path.Substring(semi + 1);
            }
            // A fade is not a place, and the title picture is not where the
            // story is.
            if (path == "black" || path == "white") return "";
            int slash = path.LastIndexOfAny(new char[] { '/', '\\' });
            string stem = slash >= 0 ? path.Substring(slash + 1) : path;
            int dot = stem.LastIndexOf('.');
            if (dot > 0) stem = stem.Substring(0, dot);
            string folder = "";
            if (slash > 0)
            {
                int prev = path.LastIndexOfAny(new char[] { '/', '\\' }, slash - 1);
                folder = path.Substring(prev + 1, slash - prev - 1);
            }
            if (folder == "title") return "";
            // A scene Arvin has named, by its own picture, wins over the folder.
            // The script numbers its variants, so the number is not part of the
            // name: chess1.png is the chessboard.
            string word = stem;
            int cut = word.Length;
            while (cut > 0 && char.IsDigit(word[cut - 1])) cut--;
            word = word.Substring(0, cut).Trim();
            switch (word.ToLowerInvariant())
            {
                case "chess": return "the chessboard of murders";
            }
            /* 0.43: no folder names. A folder tells us the room, not the scene:
               "the main building" and "the airport" are names the dialogue gives
               itself, so the line repeated what the player was about to hear and
               the tester called it noise. A place is named only when the picture
               carries something the words do not, which is what the table above
               is for. Everything else stays quiet. */
            return "";
        }

        // Say the place the picture has moved to, if it has moved and has not
        // been said yet. Called just before the reader says something, so the
        // cue sits in the pause instead of on top of a sentence.
        static void SayPendingPlace()
        {
            if (pendingPlace.Length == 0) return;
            string cue = "At " + pendingPlace + ".";
            pendingPlace = "";
            Speech.Speak(cue, false);
        }

        // A control menu item as words. Older builds send the pause menu down
        // the choice path, with the script's leading format marker still on it:
        // ^Music/SoundEffect+ is Music/SoundEffect+.
        static string CleanControl(string s)
        {
            s = s.Trim();
            if (s.Length > 0 && s[0] == '^')
            {
                s = s.Substring(1);
                if (s.Length > 0 && s[0] == '~')
                {
                    int end = s.IndexOf('~', 1);
                    if (end > 0) s = s.Substring(end + 1);
                }
                s = s.TrimStart(' ', '>');
            }
            return s;
        }

        // The script's own button names, said as words.
        static string NiceName(string raw)
        {
            string s = raw.Trim();
            // A trailing " b" or " w" is the button's other state, not a word:
            // r_btn_page1_b is page 1, and the Question Arcs save screen names
            // every slot "savearea w".
            if (s.EndsWith(" b", StringComparison.Ordinal) || s.EndsWith(" w", StringComparison.Ordinal))
                s = s.Substring(0, s.Length - 2).TrimEnd();
            /* Compared without regard to case. The engine's own cursor sprites
               are spelled UONCUR and DONCUR in capitals, so 0.39's lower-case
               names never matched and the history screen still said "UONCUR,
               button 1 of 1" on the build that was meant to fix it. */
            string lower = s.ToLowerInvariant();
            switch (lower)
            {
                case "savearea": return "save slot";
                case "loadarea": return "load slot";
                case "unlock": return "locked";
                case "jp": return "Japanese";
                case "exit1": return "exit";
                case "oimages": return "old sprites";
                case "nimages": return "new sprites";
                case "grim": return "grimoire";
                // The history screen's two buttons are the engine's own
                // uoncur.bmp and doncur.bmp, which read out as "UONCUR".
                case "uoncur": return "scroll up";
                case "doncur": return "scroll down";
            }
            // ep4 1 is episode 4, Page1 is page 1: the word and the number, and
            // the case the script happened to use is not part of either.
            if (lower.Length > 2 && lower.StartsWith("ep", StringComparison.Ordinal) && char.IsDigit(lower[2]))
                return "episode " + lower[2];
            if (lower.Length > 4 && lower.StartsWith("page", StringComparison.Ordinal) && char.IsDigit(lower[4]))
                return "page " + lower[4];
            return s;
        }

        // "8 save slots", "3 locked": the count and the thing, not the count and
        // the thing eight times.
        static string Plural(string name)
        {
            if (name == "locked") return name;
            if (name.EndsWith("slot", StringComparison.Ordinal)) return name + "s";
            return name + "s";
        }

        // Say what has been held, once, as one utterance.
        static void FlushSay()
        {
            if (pendingSay.Length == 0) return;
            string text = pendingSay.ToString();
            string spk = pendingSpk;
            pendingSay.Length = 0;
            pendingSpk = "";
            SayRecord(spk, text, false, pendingVoiced, pendingVoicedKnown);
        }

        // Has this fragment finished a sentence? Trailing quotes and spaces are
        // part of the sentence, not a reason to wait for more.
        static bool EndsSentence(string text)
        {
            int i = text.Length - 1;
            while (i >= 0 && (text[i] == ' ' || text[i] == '"' || text[i] == '\'' || text[i] == '\u201d'))
                i--;
            if (i < 0) return true;
            char c = text[i];
            return c == '.' || c == '!' || c == '?' || c == '\u2026' || c == '\u3002' || c == '\uff01' || c == '\uff1f';
        }

        // Say one record: the speaker when it changes, then the words.
        static void SayRecord(string spk, string text, bool dedupe)
        {
            // A drawn line with a name on it is voiced: that is the old rule.
            SayRecord(spk, text, dedupe, true);
        }

        static void SayRecord(string spk, string text, bool dedupe, bool voiced)
        {
            SayRecord(spk, text, dedupe, voiced, false);
        }

        /* voicedKnown: the record itself said whether the page was voiced, so the
           flag is enough and an empty speaker name does not make it narration. */
        static void SayRecord(string spk, string text, bool dedupe, bool voiced, bool voicedKnown)
        {
            if (text.Length == 0) return;
            // A page is a few hundred characters. A record far longer than that
            // is a corrupted line, and handing it to the voice would tie the
            // speech engine up for minutes. Read the start and say so.
            if (text.Length > 4000)
                text = text.Substring(0, 4000) + " ... the rest of this line was too long to read.";
            SayPendingPlace();
            /* 0.43: a name on the page is not proof that the game voiced it.
               Narration-only used to drop every page with a speaker, so a line
               the game never voiced went missing entirely. It drops a page only
               when the engine says a voice played for it. */
            if (Speech.NarrationOnly && voiced && (voicedKnown || spk.Length > 0)) return;
            var sb = new StringBuilder();
            if (spk.Length > 0 && spk != lastSpeaker) sb.Append(spk).Append(". ");
            sb.Append(Strip(text));
            lastSpeaker = spk;
            if (dedupe)
            {
                if (sb.ToString() == lastLine) return;
                lastLine = sb.ToString();
            }
            lastSpoken = sb.ToString();
            /* 0.24: a line is queued, not cut. Interrupting meant that a line
               arriving while the previous one was still being spoken threw the
               rest of it away, which is one way text went missing. The engine
               writes a line only when its own voice has stopped, so the order
               and the timing are already right; the reader only has to keep
               them. */
            Speech.Speak(lastSpoken, false);
        }

        static void LoadSettings()
        {
            try
            {
                if (!File.Exists(settingsPath)) return;
                foreach (string raw in File.ReadAllLines(settingsPath))
                {
                    string line = raw.Trim();
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant().Replace('_', ' ');
                    string val = line.Substring(eq + 1).Trim().ToLowerInvariant();
                    bool on = (val == "on" || val == "1" || val == "true" || val == "yes");
                    if (key == "line by line") Speech.LineByLine = on;
                    else if (key == "narration only") Speech.NarrationOnly = on;
                }
                Diag("settings: line by line " + (Speech.LineByLine ? "on" : "off")
                     + ", narration only " + (Speech.NarrationOnly ? "on" : "off"));
            }
            catch (Exception e)
            {
                Diag("could not read the settings file: " + e.Message);
            }
        }

        static void SaveSettings()
        {
            try
            {
                File.WriteAllText(settingsPath,
                    "line by line = " + (Speech.LineByLine ? "on" : "off") + "\r\n" +
                    "narration only = " + (Speech.NarrationOnly ? "on" : "off") + "\r\n");
            }
            catch (Exception e)
            {
                Diag("could not write the settings file: " + e.Message);
            }
        }

        static void SayLine(string speaker, string text)
        {
            text = Unescape(text);
            if (text.Length == 0) return;
            if (Speech.NarrationOnly && speaker.Length > 0) return;
            var sb = new StringBuilder();
            if (speaker.Length > 0 && speaker != lastSpeaker) sb.Append(speaker).Append(". ");
            sb.Append(Strip(text));
            lastSpeaker = speaker;
            lastSpoken = sb.ToString();
            /* Queued for the same reason as SayRecord: never cut a line short. */
            Speech.Speak(lastSpoken, false);
        }

        static string Unescape(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 1 < s.Length)
                {
                    char n = s[i + 1];
                    if (n == 'n') sb.Append(' ');
                    else if (n == '"') sb.Append('"');
                    else if (n == '\\') sb.Append('\\');
                    else sb.Append(n);
                    i++;
                    continue;
                }
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        static void Handle(string json)
        {
            string t = Field(json, "t");
            // A record that ends a line ends the sentence being held. The
            // engine's own diagnostics and a music change can arrive between two
            // fragments of one sentence, and flushing on those split the sentence
            // in two: 0.34 flushed on every record that was not a fragment.
            if (t == "line" || t == "screen" || t == "focus" || t == "choice"
                || t == "menu" || t == "bg" || t == "log")
                FlushSay();
            if (t == "log")
            {
                /* 0.39: the history screen. Before this the player could open it
                   and hear nothing but "UONCUR, button 1 of 1": the engine sent
                   the page through the same path as a redraw of the page already
                   on screen, which is dropped for being a repeat. It arrives now
                   as its own record, so it is said again, marked as history. */
                string page = Strip(Unescape(Field(json, "text")));
                if (page.Length == 0) return;
                lastSpoken = "History: " + page;
                lastSpeaker = "";
                Speech.Speak(lastSpoken, false);
                return;
            }
            if (t == "focus")
            {
                string n = Field(json, "n"), of = Field(json, "of");
                string label = Field(json, "label");
                // Bridge 3 sends the name of the button. A build without it sends
                // the position only, so the older wording still works.
                /* 0.27: the save and load screens present their slots as
                   buttons with no slot number on them, so the only way to know
                   which slot a button is, is to count. Count for the player:
                   the position in the grid is the slot. */
                string nice = NiceName(label);
                if (nice == "save slot" || nice == "load slot")
                {
                    /* 0.39: the position the engine sends is the position among
                       every button on the screen, so on the save screen it said
                       "Save slot 9 of 15" for the ninth slot when there were
                       eight slots and the rest were page buttons. Count the
                       slots on the screen instead: the third slot is "3 of 8",
                       whatever else the screen carries. */
                    int slot = 0, slots = 0;
                    int wanted = 0;
                    int.TryParse(n, out wanted);
                    for (int k = 0; k < lastButtons.Count; k++)
                    {
                        if (lastButtons[k] != nice) continue;
                        slots++;
                        if (k + 1 == wanted) slot = slots;
                    }
                    if (slot > 0 && slots > 1)
                        lastSpoken = (nice == "save slot" ? "Save slot " : "Load slot ")
                                     + slot + " of " + slots;
                    else
                        lastSpoken = (nice == "save slot" ? "Save slot " : "Load slot ")
                                     + n + " of " + of;
                }
                else
                    lastSpoken = nice.Length > 0
                        ? nice + ", button " + n + " of " + of
                        : "Button " + n + " of " + of;
                // The engine now writes one record per change, but the same
                // position arriving twice in a row is still not worth saying
                // twice: a reader that repeats itself talks over the game.
                if (lastSpoken == lastFocus) return;
                lastFocus = lastSpoken;
                lastSpeaker = "";
                Speech.Speak(lastSpoken, true);
                return;
            }
            if (t == "screen")
            {
                SayPendingPlace();
                // The whole menu, once, when it appears: what is on this screen.
                string of = Field(json, "of");
                var names = new List<string>();
                int i = json.IndexOf("\"buttons\":[", StringComparison.Ordinal);
                if (i >= 0)
                {
                    int p = i + 11;
                    while (p < json.Length && json[p] != ']')
                    {
                        if (json[p] == '"')
                        {
                            var sb = new StringBuilder();
                            p++;
                            while (p < json.Length && json[p] != '"')
                            {
                                if (json[p] == '\\' && p + 1 < json.Length) { sb.Append(json[p + 1]); p += 2; continue; }
                                sb.Append(json[p]); p++;
                            }
                            names.Add(sb.ToString());
                        }
                        p++;
                    }
                }
                // 0.31: the screen list was read straight from the script's
                // button names, so a save screen said "savearea" eight times.
                // Name them, and say a run of the same button once with a count:
                // eight save slots, not eight save slots in a row.
                var keep = new List<string>();
                lastButtons = keep;
                foreach (string one in names)
                {
                    if (one.Length == 0) continue;
                    string nice = NiceName(one);
                    if (keep.Count > 0 && keep[keep.Count - 1] == nice) { keep.Add(nice); continue; }
                    keep.Add(nice);
                }
                if (keep.Count == 0) return;
                var said = new List<string>();
                for (int k = 0; k < keep.Count; )
                {
                    int run = 1;
                    while (k + run < keep.Count && keep[k + run] == keep[k]) run++;
                    said.Add(run > 1 ? run.ToString() + " " + Plural(keep[k]) : keep[k]);
                    k += run;
                }
                string spoken = "Menu: " + string.Join(", ", said.ToArray())
                    + ". " + (of.Length > 0 ? of : keep.Count.ToString()) + " buttons.";
                if (spoken == lastScreen) return;
                lastScreen = spoken;
                // 0.32: the focus is deliberately not cleared here. A screen
                // redraw sent the same focus record again and the player heard the
                // position they were already on, twice; a real move to a different
                // button still changes lastFocus and is still said.
                lastSpoken = spoken;
                lastSpeaker = "";
                Speech.Speak(spoken, true);
                return;
            }
            if (t == "diag")
            {
                Diag("engine says: " + Field(json, "what"));
                return;
            }
            if (t == "hello")
            {
                Diag("engine hello, bridge " + Field(json, "bridge"));
                return;
            }
            if (t == "start")
            {
                Diag("engine bridge " + Field(json, "bridge"));
                Diag("engine start: exe folder " + Field(json, "exe_dir")
                     + ", working directory " + Field(json, "cwd")
                     + ", paths tried " + Field(json, "tried"));
                return;
            }
            if (t == "line")
            {
                // A page record. In line-by-line mode the per-line records are
                // what get read, so a page is skipped here - except a status
                // message such as "Saved to slot 3", which is marked and is not a
                // page, and has to be heard in either mode.
                //
                /* 0.44: the page record is the only record that always carries
                   the speaker and whether the game voiced the page. Line by line
                   does not read the page itself, but the fragments it does read
                   belong to this page, so both are kept before the early return:
                   without them narration only could not tell a voiced line from
                   an unvoiced one and quietly read everything. */
                if (Field(json, "status") != "1")
                {
                    pageSpeaker = Field(json, "spk");
                    pageVoiced = Field(json, "voiced") == "1";
                }
                if (Speech.LineByLine && Field(json, "status") != "1") return;
                // The bridge leaves out a page it has already sent, but an older
                // bridge does not, and this reader has to work with those too: the
                // same line twice in a row is the same line, not a new page.
                SayRecord(Field(json, "spk"), Field(json, "text"), true,
                          Field(json, "voiced") == "1");
            }
            else if (t == "say")
            {
                // One drawn line, written when its own voice stopped. Only
                // line-by-line mode reads these; whole-page mode is already
                // covered by the page record above.
                if (!Speech.LineByLine) return;
                // 0.31: one sentence arrives as several of these, one per drawn
                // line, and several carry a held of 0 because the next line came
                // at once. Said one at a time the voice cuts itself off at every
                // fragment. Hold them and say the sentence when it is whole.
                string spk = Field(json, "spk");
                string text = Field(json, "text");
                // A fragment that is only spaces carries no words, and saying it
                // produced a bare speaker name on its own: "Beatrice." and
                // nothing else.
                if (text.Trim().Length == 0) return;
                /* 0.44: the engine names the speaker on the first fragment of a
                   page and leaves it empty on the rest, so a fragment of a
                   voiced line arrived here looking like narration. It takes the
                   page's speaker, and the page's voiced flag, from the page
                   record above. */
                if (spk.Length == 0) spk = pageSpeaker;
                /* 0.47: the line carries the page's own voiced flag when the engine
                   is new enough to send it, and that is the only thing a
                   line-by-line read can trust: the page record for these lines has
                   not been written yet. */
                string lineVoiced = Field(json, "voiced");
                pendingVoicedKnown = lineVoiced.Length > 0;
                pendingVoiced = pendingVoicedKnown ? (lineVoiced == "1") : pageVoiced;
                // The engine names the speaker on the first fragment of a line
                // and leaves it empty on the rest. An empty speaker is the same
                // speaker continuing, not a change: 0.31 to 0.34 treated it as a
                // change and said every fragment as its own utterance.
                if (pendingSay.Length > 0 && spk.Length > 0 && spk != pendingSpk) FlushSay();
                if (pendingSay.Length > 0) pendingSay.Append(' ');
                pendingSay.Append(text);
                // The first speaker of the sentence is the sentence's speaker:
                // assigning every fragment's emptied the name on the second one.
                if (pendingSpk.Length == 0) pendingSpk = spk;
                if (EndsSentence(text) || pendingSay.Length > 400) FlushSay();
            }
            else if (t == "menulist")
            {
                // 0.38: the game's own control menus arrive through the same
                // path as story choices. The engine marks a control list and
                // names its items; it is said as a menu with how many there are,
                // and moving through it still speaks each item with its place.
                string of = Field(json, "of");
                var items = new List<string>();
                int i0 = json.IndexOf("\"items\":[", StringComparison.Ordinal);
                if (i0 >= 0)
                {
                    int p0 = i0 + 9;
                    while (p0 < json.Length && json[p0] != ']')
                    {
                        if (json[p0] == '"')
                        {
                            var sb = new StringBuilder();
                            p0++;
                            while (p0 < json.Length && json[p0] != '"')
                            {
                                if (json[p0] == '\\' && p0 + 1 < json.Length) { sb.Append(json[p0 + 1]); p0 += 2; continue; }
                                sb.Append(json[p0]); p0++;
                            }
                            items.Add(sb.ToString());
                        }
                        p0++;
                    }
                }
                if (items.Count == 0) return;
                string said = "Menu: " + string.Join(", ", items.ToArray())
                              + ". " + (of.Length > 0 ? of : items.Count.ToString())
                              + (items.Count == 1 ? " item." : " items.");
                if (said == lastScreen) return;
                lastScreen = said;
                lastSpoken = said;
                lastSpeaker = "";
                Speech.Speak(said, true);
            }
            else if (t == "choice")
            {
                SayPendingPlace();
                string n = Field(json, "n"), of = Field(json, "of");
                string text = CleanControl(Strip(Field(json, "text")));
                lastSpoken = "Choice " + n + " of " + of + ": " + text;
                lastSpeaker = "";
                Speech.Speak(lastSpoken, true);
            }
            else if (t == "bgm")
            {
                if (!announceMusic) return;
                string file = Field(json, "file");
                int slash = file.LastIndexOfAny(new char[] { '/', '\\' });
                string stem = slash >= 0 ? file.Substring(slash + 1) : file;
                int dot = stem.LastIndexOf('.');
                if (dot > 0) stem = stem.Substring(0, dot);
                if (stem.Length == 0) return;
                lastSpoken = "Music: " + stem;
                Speech.Speak(lastSpoken, false);
            }
            else if (t == "menu")
            {
                string item = Strip(Field(json, "item"));
                lastSpoken = "Menu: " + item;
                Speech.Speak(lastSpoken, true);
            }
            else if (t == "bg")
            {
                /* 0.41: where the scene is, and only when it is somewhere new.
                   A fade says nothing, an unnamed room says nothing, and the
                   place is held until the next line rather than spoken over
                   whatever is being read. */
                string place = PlaceName(Field(json, "file"));
                if (place.Length == 0) return;
                if (place == lastPlace) return;
                lastPlace = place;
                pendingPlace = place;
            }
        }

        // Dialogue in the script is wrapped in straight quotes; drop them so the
        // synthesizer does not read them as punctuation.
        static string Strip(string s)
        {
            // U+FFFD is what a byte sequence that was not valid UTF-8 turns into.
            // A log that lost a byte somewhere would otherwise be read out as
            // "replacement character" in the middle of a sentence.
            s = s.Replace("\uFFFD", "");
            s = s.Trim();
            if (s.Length > 1 && s[0] == '"') s = s.Substring(1);
            if (s.Length > 0 && s[s.Length - 1] == '"') s = s.Substring(0, s.Length - 1);
            return s.Trim();
        }

        // Minimal reader for the flat JSON objects the bridge writes.
        static string Field(string json, string key)
        {
            string pat = "\"" + key + "\":\"";
            int i = json.IndexOf(pat, StringComparison.Ordinal);
            if (i < 0)
            {
                pat = "\"" + key + "\":";
                i = json.IndexOf(pat, StringComparison.Ordinal);
                if (i < 0) return "";
                int s0 = i + pat.Length, e0 = s0;
                while (e0 < json.Length && (char.IsDigit(json[e0]) || json[e0] == '-')) e0++;
                return json.Substring(s0, e0 - s0);
            }
            i += pat.Length;
            var sb = new StringBuilder();
            while (i < json.Length)
            {
                char c = json[i];
                if (c == '\\' && i + 1 < json.Length)
                {
                    char n = json[i + 1];
                    if (n == 'n') sb.Append('\n');
                    else if (n == 'u' && i + 5 < json.Length)
                    {
                        sb.Append((char)int.Parse(json.Substring(i + 2, 4), NumberStyles.HexNumber));
                        i += 4;
                    }
                    else sb.Append(n);
                    i += 2;
                    continue;
                }
                if (c == '"') break;
                sb.Append(c);
                i++;
            }
            return sb.ToString();
        }
    }
}
