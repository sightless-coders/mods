using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace KindergartenAccess
{
    /// <summary>
    /// Finds every piece of text the game is showing. Both Unity's own UI text and TextMeshPro are
    /// looked up by name through reflection, so the plugin does not care which one a game uses, and
    /// a game that has neither simply has nothing to say.
    /// </summary>
    public static class ScreenScanner
    {
        private static readonly string[] TypeNames = { "UnityEngine.UI.Text", "TMPro.TMP_Text" };
        private static readonly Regex TagPattern = new Regex("<[^<>]{1,40}>", RegexOptions.Compiled);
        private static readonly Regex SpacePattern = new Regex("[ \t\r\n]+", RegexOptions.Compiled);

        private static Type[] cached;

        private static Type[] Types()
        {
            if (cached != null)
            {
                return cached;
            }

            var found = new List<Type>();
            foreach (var name in TypeNames)
            {
                var type = FindType(name);
                if (type != null)
                {
                    found.Add(type);
                }
            }
            cached = found.ToArray();
            return cached;
        }

        public static Type FindType(string name)
        {
            var type = Type.GetType(name);
            if (type != null)
            {
                return type;
            }

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    type = assembly.GetType(name, false);
                    if (type != null)
                    {
                        return type;
                    }
                }
                catch (Exception)
                {
                    // an assembly that will not be inspected is not a reason to stop
                }
            }
            return null;
        }

        public static string Clean(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }
            var text = TagPattern.Replace(value, " ");
            text = SpacePattern.Replace(text, " ");
            return text.Trim();
        }

        /// <summary>Everything on screen, top to bottom then left to right.</summary>
        private static readonly string[] ItemNames = { "Selectable", "Button", "Toggle", "Slider", "Dropdown" };

        /// <summary>The text one object shows, in itself or in its children, or "" when it shows none.</summary>
        public static string TextOf(GameObject go)
        {
            if (go == null)
            {
                return "";
            }

            foreach (var type in Types())
            {
                var textProperty = type.GetProperty("text");
                if (textProperty == null)
                {
                    continue;
                }

                Component[] parts;
                try
                {
                    parts = go.GetComponentsInChildren(type, true);
                }
                catch (Exception)
                {
                    continue;
                }

                var text = new StringBuilder();
                foreach (var part in parts)
                {
                    try
                    {
                        var value = Clean(textProperty.GetValue(part, null) as string);
                        if (value.Length == 0)
                        {
                            continue;
                        }
                        if (text.Length > 0)
                        {
                            text.Append(' ');
                        }
                        text.Append(value);
                    }
                    catch (Exception)
                    {
                        // one unreadable part does not stop the rest of the object being read
                    }
                }

                if (text.Length > 0)
                {
                    return text.ToString();
                }
            }

            return "";
        }

        /// <summary>
        /// Where a selected object sits among the items beside it, and how many items there are.
        /// Zero and one when the object has no siblings that look like menu items, which is how a
        /// lone item and a screen full of prose both end up saying their label without a position.
        /// </summary>
        public static int PositionOf(Transform selected, out int count)
        {
            count = 0;
            if (selected == null)
            {
                return 0;
            }

            var parent = selected.parent;
            for (int level = 0; level < 3 && parent != null; level++)
            {
                int total = 0;
                int found = 0;
                foreach (Transform sibling in parent)
                {
                    if (sibling == null || !sibling.gameObject.activeInHierarchy)
                    {
                        continue;
                    }
                    if (!IsItem(sibling.gameObject))
                    {
                        continue;
                    }
                    total++;
                    if (sibling == selected || selected.IsChildOf(sibling))
                    {
                        found = total;
                    }
                }

                if (total >= 2)
                {
                    count = total;
                    return found;
                }

                selected = parent;
                parent = parent.parent;
            }

            return 0;
        }

        private static bool IsItem(GameObject go)
        {
            foreach (var component in go.GetComponents<Component>())
            {
                if (component == null)
                {
                    continue;
                }
                var name = component.GetType().Name;
                foreach (var wanted in ItemNames)
                {
                    if (name.IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
            }
            return TextOf(go).Length > 0;
        }

        public static List<ScreenLine> Collect()
        {
            var lines = new List<ScreenLine>();

            foreach (var type in Types())
            {
                UnityEngine.Object[] found;
                try
                {
                    found = UnityEngine.Object.FindObjectsOfType(type);
                }
                catch (Exception)
                {
                    continue;
                }

                var textProperty = type.GetProperty("text");
                if (textProperty == null)
                {
                    continue;
                }

                foreach (var obj in found)
                {
                    var component = obj as Component;
                    if (component == null)
                    {
                        continue;
                    }

                    try
                    {
                        var go = component.gameObject;
                        if (go == null || !go.activeInHierarchy)
                        {
                            continue;
                        }

                        var text = Clean(textProperty.GetValue(obj, null) as string);
                        if (text.Length == 0)
                        {
                            continue;
                        }

                        var position = component.transform.position;
                        lines.Add(new ScreenLine
                        {
                            Key = component.GetInstanceID().ToString(),
                            Text = text,
                            X = position.x,
                            Y = position.y,
                        });
                    }
                    catch (Exception)
                    {
                        // a component that will not read is skipped, not fatal
                    }
                }
            }

            lines.Sort(delegate (ScreenLine a, ScreenLine b)
            {
                int byHeight = b.Y.CompareTo(a.Y);
                if (byHeight != 0)
                {
                    return byHeight;
                }
                int bySide = a.X.CompareTo(b.X);
                return bySide != 0 ? bySide : string.CompareOrdinal(a.Key, b.Key);
            });

            return lines;
        }
    }
}
