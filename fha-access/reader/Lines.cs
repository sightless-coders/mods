// Lines.cs - what the reader says, given what the game side writes.
//
// This file holds every decision the reader makes and nothing that touches
// Windows: no speech engine, no hotkeys, no file handles. That is deliberate.
// The Umineko reader grew its worst bugs in exactly this layer (a fragment read
// as its own sentence, a sentence flushed by an unrelated record, a redraw that
// repeated the position the player was already on), and here those rules can be
// tested on a table of records without a game, a voice or a screen.
//
// The records are the contract in ../CONTRACT.md. The map is a "screen" with a
// title and a list of markers, and the cursor is a "focus": the same shapes the
// Umineko reader already uses for menus, so a player who has used that reader
// hears the same words here.

using System;
using System.Collections.Generic;
using System.Text;

namespace FhaReader
{
    internal interface ISpeech
    {
        void Speak(string text, bool interrupt);
        void Stop();
    }

    internal sealed class Reader
    {
        readonly ISpeech speech;
        readonly Action<string> diag;

        public bool NarrationOnly { get; set; }
        public bool LineByLine { get; set; }
        public bool AnnounceMusic { get; set; }

        // What was said last, for the repeat key, and what was said before, so a
        // redraw does not say it twice.
        public string LastSpoken = "";
        public string LastScreen = "";
        public string LastFocus = "";
        public string LastLine = "";
        string lastLineKey = "";
        public string LastSpeaker = "";
        public string CurrentTitle = "";

        readonly StringBuilder pending = new StringBuilder();
        string pendingSpk = "";

        const int MaxUtterance = 4000;

        public Reader(ISpeech speech, Action<string> diag)
        {
            this.speech = speech;
            this.diag = diag ?? delegate { };
        }

        public void Repeat()
        {
            if (LastSpoken.Length > 0) speech.Speak(LastSpoken, true);
        }

        public void StopSpeech()
        {
            speech.Stop();
        }

        // The map key: say the whole screen again without moving. A blind player
        // who missed the list on arrival needs it more than a repeat of one line.
        public void SayScreenAgain()
        {
            if (LastScreen.Length > 0) { LastSpoken = LastScreen; speech.Speak(LastScreen, true); }
            else Repeat();
        }

        public void Handle(string json)
        {
            string t = Json.Field(json, "t");

            // A record that ends a line ends the sentence being held. Diagnostics,
            // a music change and a scene name can arrive between two fragments of
            // one sentence, and flushing on those split it in two.
            if (t == "line" || t == "screen" || t == "focus" || t == "choice"
                || t == "menu" || t == "scene" || t == "bg" || t == "bgm")
                Flush();

            switch (t)
            {
                case "line":
                    if (LineByLine && Json.Field(json, "status") != "1") return;
                    SayRecord(Json.Field(json, "spk"), Json.Field(json, "text"), true);
                    return;

                case "say":
                    if (!LineByLine) return;
                    {
                        string spk = Json.Field(json, "spk");
                        string text = Json.Field(json, "text");
                        if (text.Length == 0) return;
                        // The writer names the speaker on the first fragment of a
                        // sentence and leaves it empty on the rest. An empty
                        // speaker is the same speaker continuing, not a change.
                        if (pending.Length > 0 && spk.Length > 0 && spk != pendingSpk) Flush();
                        if (pending.Length > 0) pending.Append(' ');
                        pending.Append(text);
                        // The first fragment names the speaker; the rest leave it
                        // empty. Keeping the empty one would lose the name.
                        if (pendingSpk.Length == 0) pendingSpk = spk;
                        if (EndsSentence(text) || pending.Length > 400) Flush();
                    }
                    return;

                case "choice":
                    {
                        string n = Json.Field(json, "n"), of = Json.Field(json, "of");
                        string text = Json.Strip(Json.Field(json, "text"));
                        LastSpoken = "Choice " + n + " of " + of + ": " + text;
                        LastSpeaker = "";
                        speech.Speak(LastSpoken, true);
                    }
                    return;

                case "screen":
                    SayScreen(json);
                    return;

                case "focus":
                    SayFocus(json);
                    return;

                case "scene":
                    {
                        string name = Json.Strip(Json.Field(json, "name"));
                        if (name.Length == 0) return;
                        LastSpoken = "Scene: " + name;
                        speech.Speak(LastSpoken, false);
                    }
                    return;

                case "menu":
                    {
                        string item = Json.Strip(Json.Field(json, "item"));
                        if (item.Length == 0) return;
                        LastSpoken = "Menu: " + item;
                        speech.Speak(LastSpoken, true);
                    }
                    return;

                case "bgm":
                    if (!AnnounceMusic) return;
                    {
                        string file = Json.Field(json, "file");
                        int slash = file.LastIndexOfAny(new char[] { '/', '\\' });
                        string stem = slash >= 0 ? file.Substring(slash + 1) : file;
                        int dot = stem.LastIndexOf('.');
                        if (dot > 0) stem = stem.Substring(0, dot);
                        if (stem.Length == 0) return;
                        LastSpoken = "Music: " + stem;
                        speech.Speak(LastSpoken, false);
                    }
                    return;

                case "diag":
                    diag("game says: " + Json.Field(json, "what"));
                    return;

                case "hello":
                case "start":
                    diag("game side says hello (" + Json.Field(json, "bridge") + ")");
                    return;

                default:
                    return;
            }
        }

        // The whole map or menu, once, when it appears: where you are, then what
        // is on it. A run of identical markers is said once with a count, which
        // is what stopped a save screen from saying "save slot" eight times.
        void SayScreen(string json)
        {
            string title = Json.Strip(Json.Field(json, "title"));
            string of = Json.Field(json, "of");
            string[] raw = Json.Array(json, "buttons");

            var items = new List<string>();
            foreach (string one in raw)
            {
                string nice = Json.Strip(one);
                if (nice.Length > 0) items.Add(nice);
            }
            if (items.Count == 0 && title.Length == 0) return;

            var said = new List<string>();
            for (int k = 0; k < items.Count; )
            {
                int run = 1;
                while (k + run < items.Count && items[k + run] == items[k]) run++;
                said.Add(run > 1 ? run + " " + Plural(items[k]) : items[k]);
                k += run;
            }

            var sb = new StringBuilder();
            if (title.Length > 0) sb.Append(title).Append(". ");
            if (said.Count > 0)
            {
                sb.Append(string.Join(", ", said.ToArray()));
                string count = of.Length > 0 ? of : said.Count.ToString();
                sb.Append(". ").Append(count).Append(said.Count == 1 ? " marker." : " markers.");
            }
            string spoken = sb.ToString();
            CurrentTitle = title;
            if (spoken == LastScreen) return;
            LastScreen = spoken;
            LastSpoken = spoken;
            LastSpeaker = "";
            // The focus is deliberately not cleared: a redraw sends the same
            // focus again, and a player should not hear their position twice.
            speech.Speak(spoken, true);
        }

        // Where the cursor is. The writer composes the label from the marker table
        // (spot, character, badge, seen state), so this only adds the position.
        void SayFocus(string json)
        {
            string n = Json.Field(json, "n"), of = Json.Field(json, "of");
            string label = Json.Strip(Json.Field(json, "label"));
            LastSpoken = label.Length > 0
                ? label + ", button " + n + " of " + of
                : "Button " + n + " of " + of;
            if (LastSpoken == LastFocus) return;
            LastFocus = LastSpoken;
            LastSpeaker = "";
            speech.Speak(LastSpoken, true);
        }

        static string Plural(string name)
        {
            if (name.EndsWith("marker", StringComparison.Ordinal)) return name + "s";
            if (name.EndsWith("s", StringComparison.Ordinal)) return name;
            return name + "s";
        }

        // Say whatever fragment is still being held. The live reader never needs
        // this - the next record of a flushing kind ends the sentence - but a dry
        // run ends at the end of the file and must not swallow the last fragment.
        public void FlushPending()
        {
            Flush();
        }

        void Flush()
        {
            if (pending.Length == 0) return;
            string text = pending.ToString();
            string spk = pendingSpk;
            pending.Length = 0;
            pendingSpk = "";
            SayRecord(spk, text, false);
        }

        static bool EndsSentence(string text)
        {
            int i = text.Length - 1;
            while (i >= 0 && (text[i] == ' ' || text[i] == '"' || text[i] == '\'' || text[i] == '\u201d'))
                i--;
            if (i < 0) return true;
            char c = text[i];
            return c == '.' || c == '!' || c == '?' || c == '\u2026' || c == '\u3002'
                || c == '\uff01' || c == '\uff1f';
        }

        void SayRecord(string spk, string text, bool dedupe)
        {
            text = Json.Strip(text);
            if (text.Length == 0) return;
            if (text.Length > MaxUtterance)
                text = text.Substring(0, MaxUtterance) + " ... the rest of this line was too long to read.";
            if (NarrationOnly && spk.Length > 0) return;
            var sb = new StringBuilder();
            if (spk.Length > 0 && spk != LastSpeaker) sb.Append(spk).Append(". ");
            sb.Append(text);
            LastSpeaker = spk;
            string spoken = sb.ToString();
            if (dedupe)
            {
                // Compared with the speaker included: the same words from a
                // different mouth are a different page, and the same words from
                // the same mouth are the page the engine already said.
                string key = spk + "\u0001" + text;
                if (key == lastLineKey) return;
                lastLineKey = key;
                LastLine = spoken;
            }
            LastSpoken = spoken;
            // Queued, never cut: a line that arrives while the last one is still
            // being read must not throw the rest of it away.
            speech.Speak(spoken, false);
        }
    }
}
