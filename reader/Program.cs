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
//   Ctrl+Alt+R  repeat the last line
//   Ctrl+Alt+S  stop speech
//   Ctrl+Alt+N  toggle narration-only (skip dialogue that the game already voices)
//   Ctrl+Alt+Q  quit the reader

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
        public static bool NarrationOnly;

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

        public static void Speak(string text, bool interrupt)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (useNvda) Nvda.Speak(text, interrupt);
            else
            {
                if (interrupt) sapi.SpeakAsyncCancelAll();
                sapi.SpeakAsync(text);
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
        static bool announceMusic;
        static string lastSpoken = "";
        static long lastSerial = -1;
        static bool stateMode;
        static bool logGiven;
        static string lastSpeaker = "";

        const int MOD_ALT = 0x1, MOD_CONTROL = 0x2;
        const int WM_HOTKEY = 0x0312;
        const int VK_R = 0x52, VK_S = 0x53, VK_N = 0x4E, VK_Q = 0x51;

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

            if (!logGiven && !File.Exists(logPath))
            {
                // The Fata Morgana bridge writes to %APPDATA%; find it without
                // making the player pass a path.
                string fata = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "FataA11y-current.txt");
                if (File.Exists(fata)) logPath = fata;
            }

            Speech.Init();
            Console.WriteLine("Reader. Log: " + Path.GetFullPath(logPath));

            var tail = new Thread(TailLoop) { IsBackground = true };
            tail.Start();

            RegisterHotKey(IntPtr.Zero, 1, MOD_CONTROL | MOD_ALT, VK_R);
            RegisterHotKey(IntPtr.Zero, 2, MOD_CONTROL | MOD_ALT, VK_S);
            RegisterHotKey(IntPtr.Zero, 3, MOD_CONTROL | MOD_ALT, VK_N);
            RegisterHotKey(IntPtr.Zero, 4, MOD_CONTROL | MOD_ALT, VK_Q);

            MSG msg;
            while (GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
            {
                if (msg.message != WM_HOTKEY) continue;
                int id = msg.wParam.ToInt32();
                if (id == 1 && lastSpoken.Length > 0) Speech.Speak(lastSpoken, true);
                else if (id == 2) Speech.Stop();
                else if (id == 3)
                {
                    Speech.NarrationOnly = !Speech.NarrationOnly;
                    Speech.Speak(Speech.NarrationOnly ? "Narration only" : "Reading everything", true);
                }
                else if (id == 4) break;
            }

            UnregisterHotKey(IntPtr.Zero, 1);
            UnregisterHotKey(IntPtr.Zero, 2);
            UnregisterHotKey(IntPtr.Zero, 3);
            UnregisterHotKey(IntPtr.Zero, 4);
        }

        static void TailLoop()
        {
            long pos = 0;
            bool modeDecided = false;
            while (true)
            {
                try
                {
                    if (!File.Exists(logPath)) { Thread.Sleep(200); continue; }
                    if (!modeDecided)
                    {
                        stateMode = PeekFirstLine(logPath) == "FATA1";
                        modeDecided = true;
                    }
                    if (stateMode)
                    {
                        PollState();
                    }
                    else
                    {
                        using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            if (pos > fs.Length) pos = 0;          // log was recreated
                            if (pos == 0) pos = fs.Length;          // start at the end: skip history
                            fs.Seek(pos, SeekOrigin.Begin);
                            using (var sr = new StreamReader(fs, Encoding.UTF8))
                            {
                                string line;
                                while ((line = sr.ReadLine()) != null)
                                    Handle(line);
                            }
                            pos = fs.Position;
                        }
                    }
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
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
            Speech.Speak(lastSpoken, true);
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
            if (t == "line")
            {
                string spk = Field(json, "spk");
                string text = Field(json, "text");
                if (text.Length == 0) return;
                if (Speech.NarrationOnly && spk.Length > 0) return;
                var sb = new StringBuilder();
                if (spk.Length > 0 && spk != lastSpeaker) sb.Append(spk).Append(". ");
                sb.Append(Strip(text));
                lastSpeaker = spk;
                lastSpoken = sb.ToString();
                Speech.Speak(lastSpoken, true);
            }
            else if (t == "choice")
            {
                string n = Field(json, "n"), of = Field(json, "of");
                string text = Strip(Field(json, "text"));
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
        }

        // Dialogue in the script is wrapped in straight quotes; drop them so the
        // synthesizer does not read them as punctuation.
        static string Strip(string s)
        {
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
