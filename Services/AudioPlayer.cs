using System;
using System.Media;
using System.Windows;

namespace CybersecurityawarenessbotWPF.Services
{
    public static class AudioPlayer
    {
        public static void PlayGreeting(string path)
        {
            try
            {
                SoundPlayer player = new SoundPlayer(path);
                player.Load();
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}