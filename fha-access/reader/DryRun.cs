// DryRun.cs - the reader with a voice that writes instead of speaking.
//
// This exists so the record-to-speech wiring can be run on a machine with no
// NVDA, no audio device and nobody listening: feed it a canned log, read what it
// would have said. It is what the Windows build in the mods repository runs, and
// it is the only way to check the whole path - log line, reader decision, spoken
// sentence - without a game in front of it.
//
// It proves the reader says the right words in the right order. It does not
// prove NVDA or a Windows voice is audible, and nothing here should be read as
// saying it does: the stub replaces the voice entirely.

using System;
using System.IO;
using System.Text;

namespace FhaReader
{
    // Every utterance, in order, one line each. "interrupt" is what the real
    // voice would cut short; "queued" is what would wait its turn.
    internal sealed class FileSpeech : ISpeech
    {
        readonly TextWriter w;

        public FileSpeech(string path)
        {
            w = new StreamWriter(path, false, new UTF8Encoding(false));
        }

        public void Speak(string text, bool interrupt)
        {
            if (string.IsNullOrEmpty(text)) return;
            w.Write(interrupt ? "interrupt " : "queued ");
            w.WriteLine(One(text));
            w.Flush();
        }

        public void Stop()
        {
            w.WriteLine("stop");
            w.Flush();
        }

        public void Close()
        {
            try { w.Flush(); w.Dispose(); } catch { }
        }

        static string One(string text)
        {
            return text.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");
        }
    }

    internal static class DryRun
    {
        // Reads the whole log from the beginning and exits. Returns 0 when the log
        // was read, 2 when there was no log to read.
        public static int Run(string logPath, string outPath,
                              bool narrationOnly, bool lineByLine, bool announceMusic)
        {
            var speech = new FileSpeech(outPath);
            Action<string> diag = delegate(string m) { Console.Error.WriteLine(m); };
            var reader = new Reader(speech, diag);
            reader.NarrationOnly = narrationOnly;
            reader.LineByLine = lineByLine;
            reader.AnnounceMusic = announceMusic;

            try
            {
                if (!File.Exists(logPath))
                {
                    Console.Error.WriteLine("no log at " + Path.GetFullPath(logPath));
                    return 2;
                }

                Action<string> handle = delegate(string line)
                {
                    try { reader.Handle(line); }
                    catch (Exception e) { diag("skipped a line the reader could not read: " + e.Message); }
                };

                using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    long pos = Tail.ReadPass(fs, 0, handle);

                    // A canned log whose last line has no newline is still a whole
                    // record: the tail would wait for more, a dry run must not.
                    if (fs.Length > pos)
                    {
                        fs.Seek(pos, SeekOrigin.Begin);
                        var rest = new byte[fs.Length - pos];
                        int n = fs.Read(rest, 0, rest.Length);
                        string last = Encoding.UTF8.GetString(rest, 0, n).TrimEnd('\r');
                        if (last.Length > 0) handle(last);
                    }
                }

                reader.FlushPending();
                return 0;
            }
            finally { speech.Close(); }
        }
    }
}
