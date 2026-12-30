// Tests for the reader's decisions, run without a game, a voice or Windows.
//
// Every case here is either a rule the Umineko reader had to learn the hard way,
// or a rule the map needs. The point is that they keep holding while the game
// side is still undecided: whether the writer ends up as a script inside the
// game or a process beside it, it has to produce these records and this reader
// has to say them the same way.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FhaReader;

namespace FhaReader.Tests
{
    internal sealed class FakeSpeech : ISpeech
    {
        public readonly List<string> Said = new List<string>();
        public readonly List<bool> Interrupted = new List<bool>();
        public int Stops;
        public void Speak(string text, bool interrupt)
        {
            Said.Add(text);
            Interrupted.Add(interrupt);
        }
        public void Stop() { Stops++; }
        public string Last { get { return Said.Count == 0 ? "" : Said[Said.Count - 1]; } }
        public void Clear() { Said.Clear(); Interrupted.Clear(); }
    }

    internal static class Program
    {
        static int failures;

        static void Check(string what, string expected, string actual)
        {
            if (expected == actual) { Console.WriteLine("ok   " + what); return; }
            failures++;
            Console.WriteLine("FAIL " + what);
            Console.WriteLine("     expected: " + expected);
            Console.WriteLine("     actual:   " + actual);
        }

        static Reader NewReader(FakeSpeech s, out FakeSpeech speech)
        {
            speech = s;
            return new Reader(s, delegate(string m) { });
        }

        static void Main()
        {
            var s = new FakeSpeech();
            var r = NewReader(s, out s);

            // A page with a speaker.
            r.Handle("{\"t\":\"line\",\"spk\":\"Taiga\",\"text\":\"Morning, Shirou.\"}");
            Check("line carries its speaker", "Taiga. Morning, Shirou.", s.Last);

            // The same speaker again does not repeat the name.
            r.Handle("{\"t\":\"line\",\"spk\":\"Taiga\",\"text\":\"You are late.\"}");
            Check("same speaker is not named twice", "You are late.", s.Last);

            // A different speaker is named.
            r.Handle("{\"t\":\"line\",\"spk\":\"Shirou\",\"text\":\"I know.\"}");
            Check("new speaker is named", "Shirou. I know.", s.Last);

            // The same page twice in a row is one page.
            s.Clear();
            r.Handle("{\"t\":\"line\",\"spk\":\"Shirou\",\"text\":\"I know.\"}");
            Check("a repeated page is not said twice", "0", s.Said.Count.ToString());

            // Choices.
            r.Handle("{\"t\":\"choice\",\"n\":\"2\",\"of\":\"3\",\"text\":\"Go to school\"}");
            Check("choice reads its position", "Choice 2 of 3: Go to school", s.Last);

            // A map: title, markers, count.
            s.Clear();
            r.Handle("{\"t\":\"screen\",\"of\":\"3\",\"title\":\"Morning, Emiya residence\"," +
                     "\"buttons\":[\"storehouse: Illya, story, not seen\",\"living room: Saber, seen\"," +
                     "\"own room: Taiga, seen\"]}");
            Check("map is read as a list",
                  "Morning, Emiya residence. storehouse: Illya, story, not seen, living room: Saber, seen, " +
                  "own room: Taiga, seen. 3 markers.", s.Last);

            // A redraw of the same map says nothing.
            s.Clear();
            r.Handle("{\"t\":\"screen\",\"of\":\"3\",\"title\":\"Morning, Emiya residence\"," +
                     "\"buttons\":[\"storehouse: Illya, story, not seen\",\"living room: Saber, seen\"," +
                     "\"own room: Taiga, seen\"]}");
            Check("a redrawn map is not read again", "0", s.Said.Count.ToString());

            // The cursor.
            r.Handle("{\"t\":\"focus\",\"n\":\"2\",\"of\":\"3\",\"label\":\"living room: Saber, seen\"}");
            Check("focus reads the label and the position",
                  "living room: Saber, seen, button 2 of 3", s.Last);
            s.Clear();
            r.Handle("{\"t\":\"focus\",\"n\":\"2\",\"of\":\"3\",\"label\":\"living room: Saber, seen\"}");
            Check("the same position is not repeated", "0", s.Said.Count.ToString());
            r.Handle("{\"t\":\"focus\",\"n\":\"3\",\"of\":\"3\",\"label\":\"own room: Taiga, seen\"}");
            Check("a real move is read", "own room: Taiga, seen, button 3 of 3", s.Last);

            // A run of identical markers is said once with a count.
            s.Clear();
            r.Handle("{\"t\":\"screen\",\"of\":\"4\",\"title\":\"Afternoon, Fuyuki City\"," +
                     "\"buttons\":[\"no character\",\"no character\",\"harbor: Lancer, seen\"," +
                     "\"station front: Rin, new\"]}");
            Check("a run of empty rooms is counted",
                  "Afternoon, Fuyuki City. 2 no characters, harbor: Lancer, seen, station front: Rin, new. 4 markers.",
                  s.Last);

            // Fragments: the sentence is held until it is whole, and an empty
            // speaker is the same speaker continuing.
            var f = new FakeSpeech();
            var lr = NewReader(f, out f);
            lr.LineByLine = true;
            lr.Handle("{\"t\":\"say\",\"spk\":\"Saber\",\"text\":\"This is the\"}");
            lr.Handle("{\"t\":\"say\",\"spk\":\"\",\"text\":\"first time\"}");
            Check("a half sentence is not spoken", "0", f.Said.Count.ToString());
            lr.Handle("{\"t\":\"say\",\"spk\":\"\",\"text\":\"I have seen this.\"}");
            Check("the sentence is said once, with one speaker",
                  "Saber. This is the first time I have seen this.", f.Last);

            // An unrelated record does not split the held sentence in two, and the
            // sentence still comes out once.
            var g = new FakeSpeech();
            var gr = NewReader(g, out g);
            gr.LineByLine = true;
            gr.Handle("{\"t\":\"say\",\"spk\":\"Rin\",\"text\":\"Do you\"}");
            gr.Handle("{\"t\":\"diag\",\"what\":\"music change\"}");
            gr.Handle("{\"t\":\"say\",\"spk\":\"\",\"text\":\"understand?\"}");
            Check("a diagnostic between fragments does not split the sentence",
                  "Rin. Do you understand?", g.Last);

            // Whole page mode ignores fragment records but not status lines.
            var h = new FakeSpeech();
            var hr = NewReader(h, out h);
            hr.Handle("{\"t\":\"say\",\"spk\":\"Rin\",\"text\":\"Ignored.\"}");
            Check("whole page mode ignores fragments", "0", h.Said.Count.ToString());
            hr.Handle("{\"t\":\"line\",\"status\":\"1\",\"text\":\"Saved to slot 3\"}");
            Check("a status line is read in whole page mode", "Saved to slot 3", h.Last);

            // Long text is capped rather than tying the voice up.
            var k = new FakeSpeech();
            var kr = NewReader(k, out k);
            kr.Handle("{\"t\":\"line\",\"spk\":\"\",\"text\":\"" + new string('a', 5000) + "\"}");
            Check("a very long line is capped",
                  new string('a', 4000) + " ... the rest of this line was too long to read.", k.Last);

            // Escapes and the byte that was not UTF-8.
            var e = new FakeSpeech();
            var er = NewReader(e, out e);
            er.Handle("{\"t\":\"line\",\"spk\":\"\",\"text\":\"He said \\\"go\\\" \\u2014 and left.\uFFFD\"}");
            Check("escapes are read and a lost byte is dropped",
                  "He said \"go\" \u2014 and left.", e.Last);

            // The map key says the whole screen again, from the last screen record.
            var m = new FakeSpeech();
            var mr = NewReader(m, out m);
            mr.Handle("{\"t\":\"screen\",\"of\":\"2\",\"title\":\"Night, Fuyuki City\"," +
                      "\"buttons\":[\"bridge: Archer, story, not seen\",\"harbor: Lancer, seen\"]}");
            m.Clear();
            mr.SayScreenAgain();
            Check("the map key reads the whole screen again",
                  "Night, Fuyuki City. bridge: Archer, story, not seen, harbor: Lancer, seen. 2 markers.", m.Last);

            // Tail: only whole lines are consumed, and a half line is left alone.
            string path = Path.Combine(Path.GetTempPath(), "fha-tail-" + Guid.NewGuid().ToString("N") + ".jsonl");
            File.WriteAllText(path, "{\"t\":\"line\",\"text\":\"one\"}\n{\"t\":\"line\",\"text\":\"two\"}\n{\"t\":\"li");
            var lines = new List<string>();
            long pos;
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                pos = Tail.ReadPass(fs, 0, delegate(string line) { lines.Add(line); });
            Check("tail reads the whole lines only", "2", lines.Count.ToString());
            Check("tail stops at the half line", "{\"t\":\"line\",\"text\":\"two\"}", lines[1]);
            File.AppendAllText(path, "ne\",\"text\":\"three\"}\n");
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                Tail.ReadPass(fs, pos, delegate(string line) { lines.Add(line); });
            Check("the finished line is read on the next pass", "3", lines.Count.ToString());
            Check("the finished line is whole", "{\"t\":\"line\",\"text\":\"three\"}", lines[2]);
            File.Delete(path);

            // A whole visit, end to end: the file on disk, the tail, the reader,
            // and the words a player would hear, in order.
            {
                string fixture = Path.Combine(AppContext.BaseDirectory, "fixtures", "visit.jsonl");
                var v = new FakeSpeech();
                var vr = NewReader(v, out v);
                using (var fs = new FileStream(fixture, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    Tail.ReadPass(fs, 0, delegate(string line) { vr.Handle(line); });
                var expected = new[]
                {
                    "Scene: Morning, Emiya residence",
                    "Morning, Emiya residence. storehouse: Illya, story, not seen, living room: Saber, seen, own room: Taiga, seen. 3 markers.",
                    "storehouse: Illya, story, not seen, button 1 of 3",
                    "Illya. You came to see me?",
                    "Choice 1 of 2: Say you were worried",
                    "Afternoon, Emiya residence. courtyard: no character, storehouse: Saber, seen. 2 markers.",
                    "storehouse: Saber, seen, button 2 of 2",
                };
                Check("a whole visit is read in order", string.Join(" | ", expected), string.Join(" | ", v.Said.ToArray()));
            }

            // The headless run, which is what the Windows build executes: the same
            // log, through the same reader, with a voice that writes instead of
            // speaking. If this file and the shipped one ever disagree, the build
            // machine would pass while a player hears something else.
            {
                string fixture = Path.Combine(AppContext.BaseDirectory, "fixtures", "visit.jsonl");
                string expectedPath = Path.Combine(AppContext.BaseDirectory, "fixtures", "visit.expected.txt");
                string saidPath = Path.Combine(Path.GetTempPath(), "fha-said-" + Guid.NewGuid().ToString("N") + ".txt");
                int code = DryRun.Run(fixture, saidPath, false, false, false);
                Check("the headless run reads the log", "0", code.ToString());
                string want = File.ReadAllText(expectedPath).Replace("\r\n", "\n").TrimEnd();
                string got = File.Exists(saidPath) ? File.ReadAllText(saidPath).Replace("\r\n", "\n").TrimEnd() : "";
                Check("the headless run says the same words", want, got);
                if (File.Exists(saidPath)) File.Delete(saidPath);
            }

            Console.WriteLine();
            Console.WriteLine(failures == 0 ? "all tests passed" : failures + " failed");
            Environment.Exit(failures == 0 ? 0 : 1);
        }
    }
}
