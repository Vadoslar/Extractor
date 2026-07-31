using ExtractorMaui.Services;
using SkiaSharp;
using SkiaSharp.Skottie;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using Animation = SkiaSharp.Skottie.Animation;

namespace ExtractorMaui
{
    public partial class AppShell : Shell
    {
        private Animation? _transitionAnimation;
        private readonly TimerControlService _timerControl;
        private bool _isAnimating = false;
        private DateTime _animationStartTime;

        private Grid? _animationOverlay;
        private SKCanvasView? _lottieView;

        public AppShell(TimersStatusService timersStatus, TimerControlService timerControl)
        {
            InitializeComponent();
            BindingContext = timersStatus;
            _timerControl = timerControl;
            LoadTransitionAnimation();
            this.Navigated += OnShellNavigated;
        }

        //Animacion de transicion
        private async void LoadTransitionAnimation()
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("transition.json");
                _transitionAnimation = Animation.Create(stream);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando animación: {ex.Message}");
            }
        }

        private async void OnShellNavigated(object? sender, ShellNavigatedEventArgs e)
        {
            if (_isAnimating || _transitionAnimation == null) return;

            // Evitar animación en navegación inicial o a otras rutas
            if (CurrentPage == null) return;

            _isAnimating = true;
            _animationStartTime = DateTime.UtcNow;

            // Crear overlay idéntico al que usas en VBS
            var overlay = new Grid
            {
                BackgroundColor = Color.FromArgb("#80000000"),
                IsVisible = true,
                Opacity = 1
            };

            var lottieView = new SKCanvasView
            {
                HeightRequest = 150,
                WidthRequest = 150,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            lottieView.PaintSurface += OnTransitionPaintSurface;
            overlay.Children.Add(lottieView);

            // Insertar overlay en la página actual
            var page = CurrentPage as ContentPage;
            if (page == null)
            {
                _isAnimating = false;
                return;
            }

            // Asegurar que el Content sea un Grid para poder superponer
            if (page.Content is not Grid mainGrid)
            {
                mainGrid = new Grid();
                if (page.Content != null)
                    mainGrid.Children.Add(page.Content);
                page.Content = mainGrid;
            }

            mainGrid.Children.Add(overlay);
            Grid.SetRowSpan(overlay, mainGrid.RowDefinitions.Count > 0 ? mainGrid.RowDefinitions.Count : 1);

            // Timer para refrescar el canvas y detener la animación al terminar
            var timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += (s, args) =>
            {
                lottieView.InvalidateSurface();

                var elapsed = (DateTime.UtcNow - _animationStartTime).TotalSeconds;
                var duration = _transitionAnimation?.Duration.TotalSeconds ?? 1.5;
                if (elapsed >= duration)
                {
                    timer.Stop();
                    mainGrid.Children.Remove(overlay);
                    lottieView.PaintSurface -= OnTransitionPaintSurface;
                    _isAnimating = false;
                }
            };
            timer.Start();
        }

        private void OnTransitionPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            if (_transitionAnimation == null) return;

            var elapsed = (float)(DateTime.UtcNow - _animationStartTime).TotalSeconds;
            var duration = (float)_transitionAnimation.Duration.TotalSeconds;
            if (duration <= 0) duration = 1.5f;

            var time = elapsed % duration;
            var rect = new SKRect(0, 0, e.Info.Width, e.Info.Height);

            _transitionAnimation.SeekFrameTime(time);
            _transitionAnimation.Render(canvas, rect);
        }

        //Timers
        private async void ToggleVbs(object sender, EventArgs e)
        {
            var button = (Button)sender;
            
            if (_timerControl.TimerVbs.IsPaused == true)
            {
                await VbsLabel.FadeToAsync(1.0, 50);
                await button.FadeToAsync(1.0, 50);
                _timerControl.TimerVbs.Resume();
                button.Text = "II";
            }
            else
            {
                await VbsLabel.FadeToAsync(0.7, 50);
                await button.FadeToAsync(0.7, 50);
                button.Text = "▶️";
                _timerControl.TimerVbs.Pause();
            }
        }
        private async void ToggleMove(object sender, EventArgs e)
        {
            var button = (Button)sender;

            if (_timerControl.TimerMove.IsPaused == true)
            {
                await MoveLabel.FadeToAsync(1.0, 50);
                await button.FadeToAsync(1.0, 50);
                _timerControl.TimerMove.Resume();
                button.Text = "II";
            }
            else
            {
                await MoveLabel.FadeToAsync(0.7, 50);
                await button.FadeToAsync(0.7, 50);
                button.Text = "▶️";
                _timerControl.TimerMove.Pause();
            }
        }
        private async void ToggleEmails(object sender, EventArgs e)
        {
            var button = (Button)sender;

            if (_timerControl.TimerEmails.IsPaused == true)
            {
                await EmailsLabel.FadeToAsync(1.0, 50);
                await button.FadeToAsync(1.0, 50);
                _timerControl.TimerEmails.Resume();
                button.Text = "II";
            }
            else
            {
                await EmailsLabel.FadeToAsync(0.7, 50);
                await button.FadeToAsync(0.7, 50);
                button.Text = "▶️";
                _timerControl.TimerEmails.Pause();
            }
        }
        private async void ToggleCheck(object sender, EventArgs e)
        {
            var button = (Button)sender;

            if (_timerControl.TimerCheck.IsPaused == true)
            {
                await CheckLabel.FadeToAsync(1.0, 50);
                await button.FadeToAsync(1.0, 50);
                _timerControl.TimerCheck.Resume();
                button.Text = "II";
            }
            else
            {
                await CheckLabel.FadeToAsync(0.7, 50);
                await button.FadeToAsync(0.7, 50);
                button.Text = "▶️";
                _timerControl.TimerCheck.Pause();
            }
        }
        private async void ToggleDelete(object sender, EventArgs e)
        {
            var button = (Button)sender;

            if (_timerControl.TimerDelete.IsPaused == true)
            {
                await DeleteLabel.FadeToAsync(1.0, 50);
                await button.FadeToAsync(1.0, 50);
                _timerControl.TimerDelete.Resume();
                button.Text = "II";
            }
            else
            {
                await DeleteLabel.FadeToAsync(0.7, 50);
                await button.FadeToAsync(0.7, 50);
                button.Text = "▶️";
                _timerControl.TimerDelete.Pause();
            }
        }
        private async void ToggleSmartsheet(object sender, EventArgs e)
        {
            var button = (Button)sender;

            if (_timerControl.TimerSmartsheet.IsPaused == true)
            {
                await SmartsheetLabel.FadeToAsync(1.0, 50);
                await button.FadeToAsync(1.0, 50);
                _timerControl.TimerSmartsheet.Resume();
                button.Text = "II";
            }
            else
            {
                await SmartsheetLabel.FadeToAsync(0.7, 50);
                await button.FadeToAsync(0.7, 50);
                button.Text = "▶️";
                _timerControl.TimerSmartsheet.Pause();
            }
        }
    }
}