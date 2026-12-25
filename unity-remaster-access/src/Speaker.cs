using System;
using System.Runtime.InteropServices;

namespace UnityRemasterAccess
{
    /// <summary>
    /// Speech through the screen reader (Tolk, which covers NVDA and JAWS), the Windows voice when
    /// Tolk is not there, and the log when neither is.
    /// </summary>
    public static class Speaker
    {
        private const string TolkDll = "Tolk.dll";

        [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void Tolk_Load();

        [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
        private static extern bool Tolk_IsLoaded();

        [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        private static extern void Tolk_Output(string text, bool interrupt);

        [DllImport(TolkDll, CallingConvention = CallingConvention.Cdecl)]
        private static extern bool Tolk_TrySAPI(bool trySapi);

        private static string mode = "none";
        private static object windowsVoice;
        private static Action<string, bool> log;

        public static string Mode
        {
            get { return mode; }
        }

        public static void Initialize(Action<string, bool> logLine)
        {
            log = logLine;

            try
            {
                Tolk_Load();
                if (Tolk_IsLoaded())
                {
                    Tolk_TrySAPI(true);
                    mode = "tolk";
                    return;
                }
            }
            catch (Exception)
            {
                // Tolk.dll is not next to the plugin; fall through to the Windows voice.
            }

            try
            {
                var synthType = Type.GetType("System.Speech.Synthesis.SpeechSynthesizer, System.Speech");
                if (synthType != null)
                {
                    windowsVoice = Activator.CreateInstance(synthType);
                    mode = "windows";
                    return;
                }
            }
            catch (Exception)
            {
                // no Windows voice either
            }

            mode = "log";
        }

        public static void Speak(string text, bool interrupt)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            if (mode == "tolk")
            {
                try
                {
                    Tolk_Output(text, interrupt);
                    return;
                }
                catch (Exception)
                {
                    mode = "log";
                }
            }

            if (mode == "windows" && windowsVoice != null)
            {
                try
                {
                    var type = windowsVoice.GetType();
                    if (interrupt)
                    {
                        type.GetMethod("SpeakAsyncCancelAll")?.Invoke(windowsVoice, null);
                    }
                    type.GetMethod("SpeakAsync", new[] { typeof(string) })?.Invoke(windowsVoice, new object[] { text });
                    return;
                }
                catch (Exception)
                {
                    mode = "log";
                }
            }

            if (log != null)
            {
                log("[speech] " + text, false);
            }
        }
    }
}
