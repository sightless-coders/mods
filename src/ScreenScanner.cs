using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace UnityRemasterAccess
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

        private static Type FindType(string name)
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
