// Speech.cs - the two voices, in the order the player is most likely to want.
//
// NVDA first through nvdaControllerClient, then the Windows voice through
// System.Speech. Same order and same fallback as the Umineko reader, so a player
// who has used that one hears the same voice here.

#if NETFRAMEWORK
using System;
using System.Speech.Synthesis;

namespace FhaReader
{
    internal sealed class Speech : ISpeech
    {
        static readonly SpeechSynthesizer sapi = new SpeechSynthesizer();
        static bool useNvda;
        readonly Action<string> diag;

        public Speech(Action<string> diag)
        {
            this.diag = diag ?? delegate { };
        }

        public void Init()
        {
            Nvda.Probe();
            useNvda = Nvda.TestRunning();
            if (!useNvda)
            {
                sapi.SetOutputToDefaultAudioDevice();
                sapi.Rate = 1;
            }
        }

        public string VoiceName
        {
            get { return useNvda ? "NVDA" : "the Windows voice, NVDA not found"; }
        }

        public void Speak(string text, bool interrupt)
        {
            if (string.IsNullOrEmpty(text)) return;
            diag("speak: " + text);
            try
            {
                if (useNvda) Nvda.Speak(text, interrupt);
                else
                {
                    if (interrupt) sapi.SpeakAsyncCancelAll();
                    sapi.SpeakAsync(text);
                }
            }
            catch (Exception e)
            {
                // A machine with no audio device must not take the reader down.
                diag("speech failed: " + e.Message);
            }
        }

        public void Stop()
        {
            try
            {
                if (useNvda) Nvda.Stop();
                else sapi.SpeakAsyncCancelAll();
            }
            catch (Exception e) { diag("stop failed: " + e.Message); }
        }
    }
}
#endif
