using System;
using System.Media;

namespace CybersecurityBot
{
    class VoiceGreeting
    {
        public static void Play()
        {
            try
            {
                // Load and play the WAV file
                SoundPlayer player = new SoundPlayer(@"Audio\greeting.wav");
                player.PlaySync(); // Plays the sound before continuing
            }
            catch
            {
                // If the file is missing or fails
                Console.WriteLine("Could not play greeting audio.");
            }
        }
    }
}