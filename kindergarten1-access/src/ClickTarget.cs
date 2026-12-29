using System;
using System.Collections.Generic;

namespace Kindergarten1Access
{
    /// <summary>Which way a target was found, so the log and the reader can say where it lives.</summary>
    public enum TargetKind
    {
        Ui,
        World,
    }

    public enum Direction
    {
        Left,
        Right,
        Up,
        Down,
    }

    /// <summary>
    /// One thing the player can click, and where it is. No Unity types: everything here can be
    /// tested without a game, which is the only part of this plugin that can be tested without one.
    /// </summary>
    public class ClickTarget
    {
        /// <summary>Stable identity, so focus can be kept when the list is rebuilt.</summary>
        public string Key;

        /// <summary>What is said when it gets focus.</summary>
        public string Label;

        public float X;
        public float Y;
        public TargetKind Kind;

        /// <summary>
        /// True when the object carries a collider but no click handler we can find. The only way
        /// left is a real mouse click at its screen position, which is what a sighted player does.
        /// </summary>
        public bool SimulateMouse;

        /// <summary>The component to act on. The ordering logic never looks at it.</summary>
        public object Source;

        public override string ToString()
        {
            return Label ?? "";
        }
    }

    /// <summary>
    /// Puts the clickable things in the order a sighted player reads them, and moves between them
    /// in the direction the player pressed.
    /// </summary>
    public static class TargetOrder
    {
        /// <summary>
        /// Top to bottom in rows, left to right inside a row. Two things within
        /// <paramref name="rowTolerance"/> of each other vertically are on the same row, so a menu
        /// laid out with slightly different heights still reads down the list and not across it.
        /// </summary>
        public static List<ClickTarget> Reading(List<ClickTarget> targets, float rowTolerance)
        {
            var sorted = new List<ClickTarget>(targets ?? new List<ClickTarget>());
            sorted.Sort(delegate (ClickTarget a, ClickTarget b)
            {
                int byHeight = b.Y.CompareTo(a.Y);
                if (byHeight != 0)
                {
                    return byHeight;
                }
                int bySide = a.X.CompareTo(b.X);
                return bySide != 0 ? bySide : string.CompareOrdinal(a.Key ?? "", b.Key ?? "");
            });

            var rows = new List<List<ClickTarget>>();
            foreach (var target in sorted)
            {
                if (rows.Count == 0 || Math.Abs(rows[rows.Count - 1][0].Y - target.Y) > rowTolerance)
                {
                    rows.Add(new List<ClickTarget>());
                }
                rows[rows.Count - 1].Add(target);
            }

            var ordered = new List<ClickTarget>();
            foreach (var row in rows)
            {
                row.Sort(delegate (ClickTarget a, ClickTarget b)
                {
                    int bySide = a.X.CompareTo(b.X);
                    return bySide != 0 ? bySide : string.CompareOrdinal(a.Key ?? "", b.Key ?? "");
                });
                ordered.AddRange(row);
            }
            return ordered;
        }

        /// <summary>
        /// The next target in a direction. Nearest wins, with movement across the direction
        /// penalised, so the arrow key a player expects to move one way does not jump across the
        /// screen. Returns <paramref name="current"/> when there is nothing that way.
        /// </summary>
        public static int Next(List<ClickTarget> ordered, int current, Direction direction)
        {
            if (ordered == null || ordered.Count == 0)
            {
                return -1;
            }
            if (current < 0 || current >= ordered.Count)
            {
                return 0;
            }

            var from = ordered[current];
            int best = -1;
            float bestScore = float.MaxValue;

            for (int i = 0; i < ordered.Count; i++)
            {
                if (i == current)
                {
                    continue;
                }

                var to = ordered[i];
                float dx = to.X - from.X;
                float dy = to.Y - from.Y;
                float score;

                switch (direction)
                {
                    case Direction.Right:
                        if (dx <= 0.01f)
                        {
                            continue;
                        }
                        score = dx + 3f * Math.Abs(dy);
                        break;
                    case Direction.Left:
                        if (dx >= -0.01f)
                        {
                            continue;
                        }
                        score = -dx + 3f * Math.Abs(dy);
                        break;
                    case Direction.Up:
                        if (dy <= 0.01f)
                        {
                            continue;
                        }
                        score = dy + 3f * Math.Abs(dx);
                        break;
                    case Direction.Down:
                        if (dy >= -0.01f)
                        {
                            continue;
                        }
                        score = -dy + 3f * Math.Abs(dx);
                        break;
                    default:
                        continue;
                }

                if (score < bestScore || (score == bestScore && best >= 0 && i < best))
                {
                    bestScore = score;
                    best = i;
                }
            }

            return best < 0 ? current : best;
        }

        /// <summary>What the reader says when focus lands on a target.</summary>
        public static string Describe(ClickTarget target, int index, int count)
        {
            if (target == null)
            {
                return "";
            }

            var label = string.IsNullOrEmpty(target.Label) ? "unlabelled" : target.Label;
            if (count <= 0)
            {
                return label;
            }
            return label + ", " + (index + 1) + " of " + count;
        }

        /// <summary>Where a target with this key sits in the list, or -1 when it is gone.</summary>
        public static int IndexOfKey(List<ClickTarget> targets, string key)
        {
            if (targets == null || string.IsNullOrEmpty(key))
            {
                return -1;
            }

            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] != null && targets[i].Key == key)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Where the cursor should be after the screen has been looked at again. The same thing is
        /// still there: keep it, even when the list has grown around it or moved on screen. It has
        /// gone: fall back to the old position, clamped into the new list, so the cursor never ends
        /// up outside it. An empty list has no cursor at all.
        /// </summary>
        public static int RestoreIndex(List<ClickTarget> targets, string key, int previousIndex)
        {
            if (targets == null || targets.Count == 0)
            {
                return -1;
            }

            int found = IndexOfKey(targets, key);
            if (found >= 0)
            {
                return found;
            }

            if (previousIndex < 0)
            {
                return 0;
            }

            return previousIndex >= targets.Count ? targets.Count - 1 : previousIndex;
        }
    }
}
