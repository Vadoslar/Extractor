using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.Messaging;
using ExtractorMaui.Functions.Data;
using ExtractorMaui.Functions.Execute;
using ExtractorMaui.Messages;
using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using ExtractorMaui.Popups;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using Animation = SkiaSharp.Skottie.Animation;

namespace ExtractorMaui.Pages
{
    public partial class VBS : ContentPage
    {
        private List<VbsFile> _vbsFiles = [];
        private readonly VbsFunctions _functions = new();
        private readonly FindTask _find = new();
        private readonly LogsFunctions _logs = new();

        private Animation _animation;
        private DateTime _startTime;
        private bool _isReturningFromPopup = false;

        public VBS()
        {
            InitializeComponent();
            InitLottie();
            try
            {
                LoadData();
                _logs.SaveJson("VBS cargados exitosamente", "VBS", "SUCCESS");
            }
            catch{}
            
            WeakReferenceMessenger.Default.Register<VbsDataChangedMessage>(this, (r, m) =>
            {
                MainThread.BeginInvokeOnMainThread(() => LoadData());
            });
            
        }
        private async void InitLottie()
        {
            var stream = await FileSystem.OpenAppPackageFileAsync("loading.json");
            _animation = Animation.Create(stream);

            _startTime = DateTime.UtcNow;

            Dispatcher.StartTimer(TimeSpan.FromMilliseconds(16), () =>
            {
                LottieCanvas?.InvalidateSurface();
                return true;
            });
        }
        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear();

            if (_animation == null) return;

            var elapsed = (DateTime.UtcNow - _startTime).TotalSeconds;
            var duration = _animation.Duration.TotalSeconds;

            if (duration <= 0) return;

            var time = elapsed % duration;

            var rect = new SKRect(0, 0, e.Info.Width, e.Info.Height);

            _animation.SeekFrameTime(time);
            _animation.Render(canvas, rect);
        }
        private async void LoadData()
        {
            try
            {
                LoadingOverlay.IsVisible = true;
                LoadingOverlay.Opacity = 1;
                VbsCollection.IsVisible = false;

                // Simula carga (opcional si es muy rápido)
                await Task.Delay(600);

                _vbsFiles = _functions.LoadJson();
                VbsCollection.ItemsSource = _vbsFiles;

                await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);

                LoadingOverlay.IsVisible = false;
                LoadingOverlay.Opacity = 1;
                VbsCollection.IsVisible = true;
            }
            catch (Exception ex)
            {
                LoadingOverlay.IsVisible = false;
                _logs.SaveJson("No se pudieron cargar los archivos VBS: " + ex.Message, "VBS", "ERROR");
            }
        }
        private async void OnDayOfMonthClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is VbsFile file)
            {
                _isReturningFromPopup = true;
                await btn.ScaleToAsync(0.9, 50);
                await btn.ScaleToAsync(1, 50);
                LoadingOverlay.IsVisible = true;
                LoadingOverlay.Opacity = 1;

                try
                {
                    var popup = new CalendarPopup(file.DayOfMonth);
                    await this.ShowPopupAsync(popup);

                    if (popup.DiaSeleccionado != null)
                    {
                        file.DayOfMonth = popup.DiaSeleccionado;

                        await btn.FadeToAsync(0, 100);
                        btn.Text = popup.DiaSeleccionado;
                        await btn.FadeToAsync(1, 200, Easing.SpringOut);
                    }
                }
                finally
                {
                    // Ocultar loading con fade out
                    await LoadingOverlay.FadeToAsync(0, 600, Easing.CubicOut);
                    LoadingOverlay.IsVisible = false;
                    LoadingOverlay.Opacity = 1; // Restaurar opacidad para próxima vez
                }
            }
        }
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;

            try
            {
                await button.ScaleToAsync(0.95, 100, Easing.CubicIn);
                await button.ScaleToAsync(1, 100, Easing.CubicOut);

                // Mostrar loading antes de guardar
                LoadingOverlay.IsVisible = true;
                LoadingOverlay.Opacity = 1;

                button.Text = "💾 Guardando...";
                button.IsEnabled = false;

                var response = await Task.Run(() => _functions.SaveJson(_vbsFiles));
                bool success = response.ContainsKey(true);



                if (success == true)
                {
                    await button.ScaleToAsync(1.05, 100);
                    await button.ScaleToAsync(1, 100);
                    button.Text = "✅ Guardado!";
                    await DisplayAlertAsync("✅ Éxito", "Cambios guardados correctamente.", "OK");
                }
                else
                {
                    await button.ScaleToAsync(1.05, 100);
                    await button.ScaleToAsync(1, 100);
                    button.Text = "Fallo al guardar!";
                    string message = success ? response[true] : response[false];
                    await DisplayAlertAsync("Error", "No se pudo guardar, verifica los campos del archivo " + message + ".", "OK");
                }

            }
            catch (Exception ex)
            {
                button.Text = "❌ Error";
                await Task.Delay(800);
                button.Text = "💾 Guardar Cambios";
                button.IsEnabled = true;
                LoadData();
                await DisplayAlertAsync("Error", $"No se pudo guardar:\n{ex.Message}", "OK");
            }
            finally
            {

                await Task.Delay(800);
                button.Text = "💾 Guardar Cambios";
                button.IsEnabled = true;
                // Ocultar loading con fade out, incluso si hubo error
                LoadData();
                await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);
                LoadingOverlay.IsVisible = false;
                LoadingOverlay.Opacity = 1;

            }
        }
        private async void OnRowLoaded(object sender, EventArgs e)
        {
            var grid = (Grid)sender;

            if (grid.TranslationY != 0 || grid.Opacity != 1)
            {
                grid.Opacity = 0;
                grid.TranslationY = 20;

                await Task.WhenAll(
                    grid.FadeToAsync(1, 300, Easing.CubicOut),
                    grid.TranslateToAsync(0, 0, 300, Easing.CubicOut)
                );
            }
        }
        private void OnExecutionTimeTextChanged(object sender, TextChangedEventArgs e)
        {
            var entry = (Entry)sender;
            if (entry.BindingContext is VbsFile file)
            {
                // Formatear mientras escribe (opcional)
                var text = entry.Text;
                if (!string.IsNullOrWhiteSpace(text))
                {
                    // Permitir solo números y dos puntos
                    var cleaned = new string([.. text.Where(c => char.IsDigit(c) || c == ':')]);
                    if (cleaned != text)
                        entry.Text = cleaned;
                }
            }
        }
        private void ExecuteSelectedVbsFile(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var selected = button.CommandParameter as VbsFile;
            if (selected == null) return;

            _find.FindTaskManual(null, selected, null);
        }
        private void ExecuteVbs(object sender, EventArgs e)
        {
            List<VbsFile> vbsFiles = VbsCollection.ItemsSource as List<VbsFile>;

            VbsFiles files = new VbsFiles { vbsFiles = vbsFiles };

            _find.FindTaskManual(files, null, "Execute");
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (!_isReturningFromPopup)
            {
                LoadData();
            }
            _isReturningFromPopup = false;
        }
    }
}