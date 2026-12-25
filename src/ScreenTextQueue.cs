using System.Collections.Generic;

namespace UnityRemasterAccess
{
    /// <summary>One piece of text the game is showing, and where it is.</summary>
    public class ScreenLine
    {
        public string Key;
        public string Text;
        public float X;
        public float Y;

        public override string ToString()
        {
            return Text ?? "";
        }
    }

    /// <summary>
    /// Decides what to say and when. No Unity types in here, so it can be tested without a game.
    ///
    /// The game writes dialogue one character at a time, so a line is only ready once it has stopped
    /// changing for a moment. A line already said is not said again until it changes, and the same
    /// words twice in a row are only said once.
    /// </summary>
    public class ScreenTextQueue
    {
        private class Entry
        {
            public string Text;
            public double ChangedAt;
            public string Spoken;
        }

        private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();
        private readonly double stableSeconds;

        public ScreenTextQueue(double stableSeconds)
        {
            this.stableSeconds = stableSeconds;
        }

        public string LastSpoken { get; private set; } = "";

        /// <summary>Text containing any of these is skipped, so a tester can quiet a noisy label.</summary>
        public List<string> IgnoredPhrases { get; } = new List<string>();

        public bool IsIgnored(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return true;
            }
            foreach (var phrase in IgnoredPhrases)
            {
                if (!string.IsNullOrEmpty(phrase) && text.IndexOf(phrase, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        public int Count
        {
            get { return entries.Count; }
        }

        /// <summary>Tell the queue what a piece of the screen says right now.</summary>
        public void Observe(string key, string text, double now)
        {
            if (key == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(text))
            {
                entries.Remove(key);
                return;
            }

            Entry entry;
            if (!entries.TryGetValue(key, out entry))
            {
                entries[key] = new Entry { Text = text, ChangedAt = now };
                return;
            }

            if (entry.Text != text)
            {
                entry.Text = text;
                entry.ChangedAt = now;
            }
        }

        /// <summary>The component is gone; forget it, so it can speak again if it comes back.</summary>
        public void Forget(string key)
        {
            if (key != null)
            {
                entries.Remove(key);
            }
        }

        /// <summary>
        /// Lines that have stopped changing and have not been said yet, in the order they changed.
        /// At most <paramref name="max"/> of them; the rest wait for the next call.
        /// </summary>
        public List<ScreenLine> Take(double now, int max)
        {
            var ready = new List<KeyValuePair<string, Entry>>();
            foreach (var pair in entries)
            {
                var entry = pair.Value;
                if (entry.Spoken == entry.Text)
                {
                    continue;
                }
                if (IsIgnored(entry.Text))
                {
                    entry.Spoken = entry.Text;
                    continue;
                }
                if (now - entry.ChangedAt < stableSeconds)
                {
                    continue;
                }
                ready.Add(pair);
            }

            ready.Sort(delegate (KeyValuePair<string, Entry> a, KeyValuePair<string, Entry> b)
            {
                int byTime = a.Value.ChangedAt.CompareTo(b.Value.ChangedAt);
                return byTime != 0 ? byTime : string.CompareOrdinal(a.Key, b.Key);
            });

            var lines = new List<ScreenLine>();
            for (int i = 0; i < ready.Count && lines.Count < max; i++)
            {
                var entry = ready[i].Value;
                entry.Spoken = entry.Text;

                if (entry.Text == LastSpoken)
                {
                    continue; // the same words again, say nothing
                }

                LastSpoken = entry.Text;
                lines.Add(new ScreenLine { Key = ready[i].Key, Text = entry.Text });
            }
            return lines;
        }

        /// <summary>Everything on screen right now, whether it has been said or not.</summary>
        public List<ScreenLine> Snapshot()
        {
            var lines = new List<ScreenLine>();
            foreach (var pair in entries)
            {
                lines.Add(new ScreenLine { Key = pair.Key, Text = pair.Value.Text });
            }
            return lines;
        }

        /// <summary>Say the whole screen again, even the parts already said.</summary>
        public void ResetSpoken()
        {
            foreach (var entry in entries.Values)
            {
                entry.Spoken = null;
            }
            LastSpoken = "";
        }
    }
}
