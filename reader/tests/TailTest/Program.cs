// TailTest - the test the 0.2 reader needed and did not have.
//
// 0.2 shipped a tail loop that disposed a StreamReader over its FileStream and then
// asked the closed stream for its position. On a real game it threw
// ObjectDisposedException once a second and spoke nothing. This runs the reading pass
// over a file that grows the way the engine's log does, and it keeps the old way in as
// a negative control: if someone reintroduces it, this fails.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace UminekoReader
{
    internal static class TailTest
    {
        static readonly List<string> Got = new List<string>();

        static int Main()
        {
            string path = Path.Combine(Path.GetTempPath(), "tailtest-" + Guid.NewGuid().ToString("N") + ".jsonl");
            try
            {
                long pos = 0;

                // A log that already exists is history: the reader attaches at the end.
                File.WriteAllText(path, "{\"t\":\"start\"}\n{\"t\":\"hello\"}\n");
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    pos = fs.Length;
                if (!Check("history is not replayed", Got.Count == 0)) return 1;

                // Two pages appended.
                File.AppendAllText(path, "{\"t\":\"line\",\"text\":\"prima\"}\n{\"t\":\"line\",\"text\":\"seconda\"}\n");
                pos = Pass(path, pos);
                if (!Check("two appended lines are read", Got.Count == 2)) return 1;

                // Half a line, as a flush in the middle of a write leaves it.
                File.AppendAllText(path, "{\"t\":\"line\",\"text\":\"terza\"}");
                pos = Pass(path, pos);
                if (!Check("a half-written line is not taken", Got.Count == 2)) return 1;

                // The rest of that line arrives, plus one more.
                File.AppendAllText(path, "\n{\"t\":\"diag\",\"what\":\"x\"}\n");
                pos = Pass(path, pos);
                if (!Check("four lines read in all", Got.Count == 4)) return 1;
                if (!Check("the half line was completed, not doubled",
                           Got[2] == "{\"t\":\"line\",\"text\":\"terza\"}")) return 1;

                // Nothing new.
                pos = Pass(path, pos);
                if (!Check("nothing is read twice", Got.Count == 4)) return 1;

                // The engine restarts and recreates its log shorter than before.
                File.WriteAllText(path, "{\"t\":\"start\"}\n");
                pos = Pass(path, pos);
                if (!Check("a recreated log is read from the top, not treated as history",
                           pos == 14 && Got.Count == 5 && Got[4] == "{\"t\":\"start\"}")) return 1;

                // Negative control: the 0.2 way still fails, which is why this test exists.
                string old = OldWay(path);
                if (!Check("the 0.2 code still throws (control): " + old,
                           old.StartsWith("threw ObjectDisposedException"))) return 1;

                Console.WriteLine("PASS");
                return 0;
            }
            finally
            {
                try { File.Delete(path); } catch { }
            }
        }

        static long Pass(string path, long pos)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                return Tail.ReadPass(fs, pos, delegate(string line) { Got.Add(line); });
        }

        static bool Check(string what, bool ok)
        {
            Console.WriteLine((ok ? "ok   " : "FAIL ") + what);
            return ok;
        }

        // The 0.2 reading loop, kept only as the control above.
        static string OldWay(string path)
        {
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (var sr = new StreamReader(fs, Encoding.UTF8))
                        while (sr.ReadLine() != null) { }
                    long p = fs.Position;
                    return "read, position " + p;
                }
            }
            catch (Exception e)
            {
                return "threw " + e.GetType().Name + ": " + e.Message;
            }
        }
    }
}
