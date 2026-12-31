using System;

namespace KindergartenAccess
{
    /// <summary>
    /// What to say for the item a list menu has selected, and when to say it.
    ///
    /// Kept away from Unity so the rules can be tested without the game: the label, the position,
    /// and the decision not to repeat an item that has not moved.
    /// </summary>
    public static class MenuSpeech
    {
        /// <summary>"Continue, 2 of 5" when there is a position worth saying, the label alone when
        /// there is not, and nothing at all when the label could not be read.</summary>
        public static string Format(string label, int index, int count)
        {
            label = (label ?? "").Trim();
            if (label.Length == 0)
            {
                return "";
            }
            if (count >= 2 && index >= 1 && index <= count)
            {
                return label + ", " + index + " of " + count;
            }
            return label;
        }

        /// <summary>Says an item once, and says it again only when the selection actually moves.</summary>
        public sealed class Tracker
        {
            private string last = "";

            public string Last
            {
                get { return last; }
            }

            public string Update(string label, int index, int count)
            {
                var line = Format(label, index, count);
                if (line.Length == 0 || line == last)
                {
                    return "";
                }
                last = line;
                return line;
            }

            public void Forget()
            {
                last = "";
            }
        }
    }
}
