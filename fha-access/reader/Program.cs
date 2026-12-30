// FhaReader - speech companion for Fate/hollow ataraxia.
//
// Tails the event log the game side writes (fha-a11y.jsonl) and speaks what the
// game is showing: dialogue with its speaker, choices, and the map as a list of
// markers with a position. It never touches the game: no input injection, no
// screen reading, no overlay.
//
// Two things it is not allowed to know: which game side wrote the log (a script
// inside the game or a process beside it), and what a marker means. The writer
// composes the labels from the marker table and this reader says them.
//
// Global hotkeys, working while the game has focus:
//   Ctrl+Alt+R  repeat the last thing said
//   Ctrl+Alt+S  stop speaking
//   Ctrl+Alt+M  say the whole map or menu again
//   Ctrl+Alt+N  narration only (skip lines the game already voices)
//   Ctrl+Alt+L  line by line / whole page
//   Ctrl+Alt+Q  quit the reader

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace FhaReader
{
    internal static class Program
    {
        static string logPath = "fha-a11y.jsonl";
        static bool logGiven;
        static bool announceMusic;
        static string headlessOut;
        static bool speechSelfTest;

        static readonly string exeDir = AppDomain.CurrentDomain.BaseDirectory;
        static readonly string diagPath = Path.Combine(exeDir, "FhaReader.log");
        static readonly string settingsPath = Path.Combine(exeDir, "fha-reader-settings.txt");
        static readonly object diagLock = new object();

        static Reader reader;
        static Speech speech;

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

        const int MOD_ALT = 0x1, MOD_CONTROL = 0x2;
        const int WM_HOTKEY = 0x0312;
        const int VK_R = 0x52, VK_S = 0x53, VK_N = 0x4E, VK_Q = 0x51, VK_L = 0x4C, VK_M = 0x4D;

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
                else if (args[i] == "--narration-only") readerNarration = true;
                else if (args[i] == "--announce-music") announceMusic = true;
                else if (args[i] == "--line-by-line") readerLineByLine = true;
                else if (args[i] == "--headless" && i + 1 < args.Length) { headlessOut = args[i + 1]; i++; }
                else if (args[i] == "--speech-selftest") speechSelfTest = true;
            }

            // A dry run reads a canned log, writes what it would have said, and
            // exits. No window, no hotkeys, no voice: this is the only shape that
            // can be run on a build machine with nobody at the keyboard.
            if (headlessOut != null)
                Environment.Exit(DryRun.Run(logPath, headlessOut,
                                            readerNarration, readerLineByLine, announceMusic));

            if (speechSelfTest) Environment.Exit(SpeechSelfTest());

            Diag("reader start");
            Diag("exe folder: " + exeDir);
            Diag("runtime: .NET " + Environment.Version);

            speech = new Speech(Diag);
            reader = new Reader(speech, Diag);
            reader.NarrationOnly = readerNarration;
            reader.LineByLine = readerLineByLine;
            reader.AnnounceMusic = announceMusic;
            LoadSettings();
            reader.NarrationOnly = reader.NarrationOnly || readerNarration;
            reader.LineByLine = reader.LineByLine || readerLineByLine;

            if (!logGiven)
            {
                // The reader and the game normally share a folder. A shortcut with
                // its own "Start in" used to point the reader at the wrong place.
                string beside = Path.Combine(exeDir, "fha-a11y.jsonl");
                if (File.Exists(beside) || !File.Exists(logPath)) logPath = beside;
            }

            try { speech.Init(); }
            catch (Exception e) { Diag("speech failed: " + e); }

            Console.WriteLine("Reader. Log: " + Path.GetFullPath(logPath));
            Diag("watching: " + Path.GetFullPath(logPath) + " exists=" + File.Exists(logPath));

            string ready = "Fate hollow ataraxia reader ready, speaking through " + speech.VoiceName + ".";
            if (!File.Exists(logPath))
                ready = "Fate hollow ataraxia reader ready, speaking through " + speech.VoiceName
                        + ". No log yet: " + Path.GetFileName(logPath) + ".";
            if (reader.LineByLine) ready += " Line by line.";
            if (reader.NarrationOnly) ready += " Narration only.";
            Diag(ready);
            speech.Speak(ready, true);

            var tail = new Thread(TailLoop) { IsBackground = true };
            tail.Start();

            RegisterHotKey(IntPtr.Zero, 1, MOD_CONTROL | MOD_ALT, VK_R);
            RegisterHotKey(IntPtr.Zero, 2, MOD_CONTROL | MOD_ALT, VK_S);
            RegisterHotKey(IntPtr.Zero, 3, MOD_CONTROL | MOD_ALT, VK_N);
            RegisterHotKey(IntPtr.Zero, 4, MOD_CONTROL | MOD_ALT, VK_Q);
            RegisterHotKey(IntPtr.Zero, 5, MOD_CONTROL | MOD_ALT, VK_L);
            RegisterHotKey(IntPtr.Zero, 6, MOD_CONTROL | MOD_ALT, VK_M);

            MSG msg;
            while (GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
            {
                if (msg.message != WM_HOTKEY) continue;
                int id = msg.wParam.ToInt32();
                if (id == 1) reader.Repeat();
                else if (id == 2) reader.StopSpeech();
                else if (id == 6) reader.SayScreenAgain();
                else if (id == 3)
                {
                    reader.NarrationOnly = !reader.NarrationOnly;
                    SaveSettings();
                    speech.Speak(reader.NarrationOnly ? "Narration only" : "Reading everything", true);
                }
                else if (id == 5)
                {
                    reader.LineByLine = !reader.LineByLine;
                    SaveSettings();
                    speech.Speak(reader.LineByLine ? "Line by line" : "Whole page", true);
                }
                else if (id == 4) break;
            }

            for (int id = 1; id <= 6; id++) UnregisterHotKey(IntPtr.Zero, id);
        }

        static bool readerNarration, readerLineByLine;

        // Loads the real voice once and says one sentence. On a build machine with
        // no audio device the sound goes nowhere and the failure is caught and
        // reported; what this does prove is that the System.Speech assembly is
        // found at run time, which is the part a build alone cannot show.
        static int SpeechSelfTest()
        {
#if NETFRAMEWORK
            var lines = new List<string>();
            Action<string> d = delegate(string m) { lines.Add(m); Console.WriteLine("diag: " + m); };
            Speech s = new Speech(d);          // a missing System.Speech throws here
            try { s.Init(); Console.WriteLine("init: ok"); }
            catch (Exception e) { Console.WriteLine("init: failed " + e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("voice: " + s.VoiceName);
            s.Speak("Speech test from the Fate hollow ataraxia reader.", true);
            Thread.Sleep(2500);
            s.Stop();
            Console.WriteLine("selftest done");
            return 0;
#else
            Console.WriteLine("no System.Speech outside the .NET Framework build");
            return 3;
#endif
        }

        static void TailLoop()
        {
            long pos = 0;
            bool started = false;
            bool saidMissing = false;
            bool saidAppeared = false;
            DateTime lastBeat = DateTime.UtcNow;

            while (true)
            {
                try
                {
                    if (!File.Exists(logPath))
                    {
                        if (!saidMissing) { saidMissing = true; Diag("no log file yet at " + Path.GetFullPath(logPath)); }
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

                    using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        if (pos > fs.Length) { pos = 0; Diag("log got shorter, reading it again"); }
                        if (pos == 0 && !started)
                        {
                            // What is already in the log is not replayed: the player
                            // was there for it. Say in the log what was skipped so a
                            // log full of records reads differently from an empty one.
                            started = true;
                            Summarise(fs);
                            pos = fs.Length;
                            Diag("starting at the end of the log, skipping " + pos + " bytes");
                        }
                        pos = Tail.ReadPass(fs, pos, delegate(string line)
                        {
                            // One bad record must not stop the reader, and must not
                            // be read again for ever: catch here, inside the pass.
                            try
                            {
                                Diag("read: " + (line.Length > 300 ? line.Substring(0, 300) : line));
                                reader.Handle(line);
                            }
                            catch (Exception e)
                            {
                                Diag("skipped a line the reader could not read: " + e.Message);
                            }
                        });
                    }
                    if ((DateTime.UtcNow - lastBeat).TotalSeconds > 60)
                    {
                        lastBeat = DateTime.UtcNow;
                        Diag("alive, read up to " + pos + " of " + new FileInfo(logPath).Length);
                    }
                }
                catch (IOException e) { Diag("cannot read the log: " + e.Message); Thread.Sleep(500); }
                catch (UnauthorizedAccessException e) { Diag("not allowed to read the log: " + e.Message); Thread.Sleep(500); }
                catch (Exception e) { Diag("unexpected error: " + e); Thread.Sleep(1000); }
                Thread.Sleep(60);
            }
        }

        static void Summarise(FileStream fs)
        {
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
                        string t = Json.Field(line, "t");
                        if (t.Length == 0) t = "unknown";
                        counts[t] = counts.ContainsKey(t) ? counts[t] + 1 : 1;
                    }
                    var parts = new List<string>();
                    foreach (var kv in counts) parts.Add(kv.Key + "=" + kv.Value);
                    Diag("already in the log: " + total + " lines (" + string.Join(", ", parts.ToArray()) + ")");
                }
            }
            catch (Exception e) { Diag("could not read the log to summarise it: " + e.Message); }
            finally { try { fs.Seek(0, SeekOrigin.Begin); } catch { } }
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
                    if (key == "line by line") reader.LineByLine = on;
                    else if (key == "narration only") reader.NarrationOnly = on;
                }
                Diag("settings: line by line " + (reader.LineByLine ? "on" : "off")
                     + ", narration only " + (reader.NarrationOnly ? "on" : "off"));
            }
            catch (Exception e) { Diag("could not read the settings file: " + e.Message); }
        }

        static void SaveSettings()
        {
            try
            {
                File.WriteAllText(settingsPath,
                    "line by line = " + (reader.LineByLine ? "on" : "off") + "\r\n" +
                    "narration only = " + (reader.NarrationOnly ? "on" : "off") + "\r\n");
            }
            catch (Exception e) { Diag("could not write the settings file: " + e.Message); }
        }
    }
}
