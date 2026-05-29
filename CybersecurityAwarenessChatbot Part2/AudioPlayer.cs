using System;
using System.Media;

namespace CybersecurityAwarenessChatbot
{
    class AudioPlayer
    {
        public void PlayGreeting()
        {
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "greeting.wav";
                SoundPlayer player = new SoundPlayer(path);
                player.Load();
                player.PlaySync();
            }
            catch
            {
                // No crash if file missing
            }
        }
    }
}
