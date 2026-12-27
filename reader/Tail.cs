// Tail.cs - reading whatever whole lines have been appended to a growing log file.
//
// Kept apart from the reader on purpose: this is the part that broke in 0.2 (a
// StreamReader disposed over the FileStream closed it, and the loop then asked the
// closed stream for its position), and it can be tested here without speech, a game
// or Windows.

using System;
using System.IO;
using System.Text;

namespace UminekoReader
{
    internal static class Tail
    {
        // Reads from pos to the end of the file and hands every whole line to onLine.
        // Returns the position to resume from. A half-written last line is left for the
        // next pass, so a line is never spoken in pieces.
        public static long ReadPass(FileStream fs, long pos, Action<string> onLine)
        {
            if (pos > fs.Length) pos = 0;          // the log was recreated
            fs.Seek(pos, SeekOrigin.Begin);
            long end = fs.Length;
            if (end <= pos) return pos;

            var buf = new byte[end - pos];
            int read = 0;
            while (read < buf.Length)
            {
                int n = fs.Read(buf, read, buf.Length - read);
                if (n <= 0) break;
                read += n;
            }

            int start = 0;
            for (int i = 0; i < read; i++)
            {
                if (buf[i] != (byte)'\n') continue;
                int len = i - start;
                if (len > 0 && buf[start + len - 1] == (byte)'\r') len--;
                string line = Encoding.UTF8.GetString(buf, start, len);
                start = i + 1;
                if (line.Length == 0) continue;
                onLine(line);
            }
            return pos + start;                    // only whole lines are consumed
        }
    }
}
