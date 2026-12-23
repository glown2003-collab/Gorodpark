using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace Gorodpark
{
    public class AudioNotifier
    {
        private readonly string mediaDir = Path.Combine(Application.StartupPath, "media");

        private void Play(string file)
        {
            var path = Path.Combine(mediaDir, file);
            if (!File.Exists(path))
            {
                SystemSounds.Beep.Play();
                return;
            }

            try
            {
                using (var player = new SoundPlayer(path))
                    player.Play();
            }
            catch
            {
                SystemSounds.Beep.Play();
            }
        }

        public void PlayWelcome() => Play("welcome.wav");
        public void PlayPaid() => Play("paid.wav");
        public void PlayError() => Play("error.wav");
    }
}