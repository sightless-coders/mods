// Json.cs - just enough JSON for the flat records the game side writes.
//
// Same hand-rolled extractor the Umineko reader uses: one object per line, no
// nesting, no dependency to restore. Two things it must get right, because the
// records are written by a script we control and read by a voice we do not:
// escaped quotes and \uXXXX. Anything else falls back to the raw text between
// the key and the next quote.

using System;
using System.Globalization;
using System.Text;

namespace FhaReader
{
    internal static class Json
    {
        // The value of a string or bare-number field. "" when the key is absent.
        public static string Field(string json, string key)
        {
            if (string.IsNullOrEmpty(json)) return "";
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
                        int code;
                        if (int.TryParse(json.Substring(i + 2, 4), NumberStyles.HexNumber,
                                         CultureInfo.InvariantCulture, out code))
                            sb.Append((char)code);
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

        // A JSON array of strings, in order. Used for the button list on a screen.
        public static string[] Array(string json, string key)
        {
            var list = new System.Collections.Generic.List<string>();
            if (string.IsNullOrEmpty(json)) return list.ToArray();
            string pat = "\"" + key + "\":[";
            int i = json.IndexOf(pat, StringComparison.Ordinal);
            if (i < 0) return list.ToArray();
            int p = i + pat.Length;
            while (p < json.Length && json[p] != ']')
            {
                if (json[p] == '"')
                {
                    var sb = new StringBuilder();
                    p++;
                    while (p < json.Length && json[p] != '"')
                    {
                        if (json[p] == '\\' && p + 1 < json.Length)
                        {
                            char n = json[p + 1];
                            if (n == 'n') sb.Append(' ');
                            else if (n == 'u' && p + 5 < json.Length)
                            {
                                int code;
                                if (int.TryParse(json.Substring(p + 2, 4), NumberStyles.HexNumber,
                                                 CultureInfo.InvariantCulture, out code))
                                    sb.Append((char)code);
                                p += 4;
                            }
                            else sb.Append(n);
                            p += 2;
                            continue;
                        }
                        sb.Append(json[p]);
                        p++;
                    }
                    list.Add(sb.ToString());
                }
                p++;
            }
            return list.ToArray();
        }

        // Dialogue in the script is wrapped in straight quotes; drop them so the
        // voice does not read punctuation. U+FFFD is what a byte that was not
        // valid UTF-8 turns into, and hearing "replacement character" in the
        // middle of a sentence is worse than losing the byte.
        public static string Strip(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\uFFFD", "").Trim();
            if (s.Length > 1 && s[0] == '"') s = s.Substring(1);
            if (s.Length > 0 && s[s.Length - 1] == '"') s = s.Substring(0, s.Length - 1);
            return s.Trim();
        }
    }
}
