using System;
using System.Windows.Forms;

namespace Gorodpark
{
    public class CountdownAnimator
    {
        private readonly System.Windows.Forms.Timer timer;
        private int remainingSeconds;

        public event Action<int>? Tick;
        public event Action? Finished;

        public bool IsRunning => timer.Enabled;

        public CountdownAnimator()
        {
            timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) =>
            {
                if (remainingSeconds > 0) remainingSeconds--;
                Tick?.Invoke(remainingSeconds);
                if (remainingSeconds <= 0)
                {
                    timer.Stop();
                    Finished?.Invoke();
                }
            };
        }

        public void StartCountdown(int seconds)
        {
            remainingSeconds = Math.Max(0, seconds);
            timer.Start();
            Tick?.Invoke(remainingSeconds);
            if (remainingSeconds == 0)
            {
                timer.Stop();
                Finished?.Invoke();
            }
        }

        public void Stop()
        {
            timer.Stop();
        }
    }
}