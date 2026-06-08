using System.Windows;
using System.Windows.Threading;

namespace Gift
{
    public partial class MainWindow : System.Windows.Window
    {
        private const int DurationMilliseconds = 10 * 1000;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindowOnLoaded;
        }

        private void MainWindowOnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= MainWindowOnLoaded;
            FillVirtualScreen();
            PlayFireworks();
        }

        private void FillVirtualScreen()
        {
            Left = SystemParameters.VirtualScreenLeft;
            Top = SystemParameters.VirtualScreenTop;
            Width = SystemParameters.VirtualScreenWidth;
            Height = SystemParameters.VirtualScreenHeight;
        }

        private void PlayFireworks()
        {
            var random = new Random();
            var animationEnd = DateTime.Now + TimeSpan.FromMilliseconds(DurationMilliseconds);

            var timer = new DispatcherTimer(DispatcherPriority.ApplicationIdle)
            {
                Interval = TimeSpan.FromMilliseconds(260)
            };

            timer.Tick += OnTimerOnTick;
            timer.Start();

            return;

            void OnTimerOnTick(object? o, EventArgs args)
            {
                var timeLeft = (animationEnd - DateTime.Now).TotalMilliseconds;

                if (timeLeft <= 0)
                {
                    timer.Tick -= OnTimerOnTick;
                    timer.Stop();
                    Application.Current.Shutdown();
                    return;
                }

                var intensity = timeLeft / DurationMilliseconds;
                var burstCount = random.Next(2, 4);

                for (var i = 0; i < burstCount; i++)
                {
                    HandyControl.Controls.ConfettiCannon.Fire(new HandyControl.Controls.ConfettiCannon.Options
                    {
                        StartVelocity = RandomInRange(random, 24, 48),
                        Spread = RandomInRange(random, 220, 360),
                        Ticks = random.Next(60, 105),
                        ParticleCount = random.Next(35, 90) + (int) (80 * intensity),
                        Decay = RandomInRange(random, 0.88, 0.96),
                        Scalar = RandomInRange(random, 0.7, 1.45),
                        Drift = RandomInRange(random, -0.6, 0.6),
                        Origin = new Point
                        {
                            X = RandomInRange(random, 0.05, 0.95),
                            Y = RandomInRange(random, -0.25, 0.45)
                        },
                        Token = "MainWindow"
                    });
                }
            }
        }

        private static double RandomInRange(Random random, double min, double max)
        {
            return random.NextDouble() * (max - min) + min;
        }
    }
}
