// A stand-in for the Windows speech backend so the shipped reader's own files
// can be compiled on a machine that has no Windows and no .NET Framework. It is
// only ever compiled by the check project, never shipped.
using System;

namespace FhaReader
{
    internal sealed class Speech : ISpeech
    {
        public Speech(Action<string> diag) { }
        public void Init() { }
        public string VoiceName { get { return "stub"; } }
        public void Speak(string text, bool interrupt) { }
        public void Stop() { }
    }
}
