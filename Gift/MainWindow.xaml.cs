using System.Windows;
using System.Windows.Threading;

namespace Gift
{
    public partial class MainWindow : System.Windows.Window
    {
        private const int DurationMilliseconds = 5 * 1000;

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
                Interval = TimeSpan.FromMilliseconds(250)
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

                var particleCount = (int) (50 * (timeLeft / DurationMilliseconds));
                HandyControl.Controls.ConfettiCannon.Fire(new HandyControl.Controls.ConfettiCannon.Options
                {
                    StartVelocity = 30,
                    Spread = 360,
                    Ticks = 60,
                    ParticleCount = particleCount,
                    Origin = new Point
                    {
                        X = RandomInRange(random, 0.1, 0.3),
                        Y = random.NextDouble() - 0.2
                    },
                    Token = "MainWindow"
                });
                HandyControl.Controls.ConfettiCannon.Fire(new HandyControl.Controls.ConfettiCannon.Options
                {
                    StartVelocity = 30,
                    Spread = 360,
                    Ticks = 60,
                    ParticleCount = particleCount,
                    Origin = new Point
                    {
                        X = RandomInRange(random, 0.7, 0.9),
                        Y = random.NextDouble() - 0.2
                    },
                    Token = "MainWindow"
                });
            }
        }

        private static double RandomInRange(Random random, double min, double max)
        {
            return random.NextDouble() * (max - min) + min;
        }
    }
}
