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


namespace ExtractorMaui.Pages;

public partial class Email : ContentPage
{
    private List<SendFile> _sendFiles = [];
    private readonly SendFunctions _functions = new();
    private readonly Sender _send = new();
    private readonly LogsFunctions _logs = new();

    private Animation _animation;
    private DateTime _startTime;
    private bool _isReturningFromPopup = false;

    public Email()
	{
		InitializeComponent();
        InitLottie();
        try
        {
            LoadData();
            _logs.SaveJson("Emails cargados exitosamente", "EMAIL", "SUCCESS");
        }
        catch{ }

        WeakReferenceMessenger.Default.Register<SendDataChangedMessage>(this, (r, m) =>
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
            SendCollection.IsVisible = false;

            await Task.Delay(600);

            _sendFiles = _functions.LoadJson();
            SendCollection.ItemsSource = _sendFiles;

            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);

            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;

            SendCollection.IsVisible = true;
        }
        catch (Exception ex)
        {
            LoadingOverlay.IsVisible = false;
            _logs.SaveJson("No se pudieron cargar los archivos de EMAIL: " + ex.Message, "EMAIL", "ERROR");
        }
    }
    private async void OnDayOfMonthClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is SendFile file)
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

            var response = await Task.Run(() => _functions.SaveJson(_sendFiles));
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
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        LoadingOverlay.IsVisible = true;
        LoadingOverlay.Opacity = 1;
        var button = sender as Button;
        var sendFile = button?.CommandParameter as SendFile;
        if (sendFile == null) return;

        bool confirm = await DisplayAlertAsync("Eliminar",
            $"¿Eliminar la tarea '{sendFile.SendFileName}'?",
            "Sí", "No");
        if (!confirm)
        {
            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);
            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;
            return;
        }

        var originalFile = sendFile;

        try
        {
            _sendFiles.Remove(sendFile);

            SendCollection.ItemsSource = null;
            SendCollection.ItemsSource = _sendFiles;

            var result = await Task.Run(() => _functions.SaveJson(_sendFiles));
            bool success = result.ContainsKey(true);

            if (success)
            {
                await DisplayAlertAsync("Éxito", "Tarea eliminada correctamente", "OK");
            }
            else
            {
                _sendFiles.Add(originalFile);
                SendCollection.ItemsSource = null;
                SendCollection.ItemsSource = _sendFiles;
                await DisplayAlertAsync("Error", $"No se pudo eliminar: {result[false]}", "OK");
            }
        }
        catch (Exception ex)
        {
            if (!_sendFiles.Contains(originalFile))
            {
                _sendFiles.Add(originalFile);
                SendCollection.ItemsSource = null;
                SendCollection.ItemsSource = _sendFiles;
            }
            await DisplayAlertAsync("Error", $"Error al eliminar: {ex.Message}", "OK");
        }
        finally
        {
            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);
            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;
        }
    }
    private async void OnAddClicked(object sender, EventArgs e)
    {
        LoadingOverlay.IsVisible = true;
        LoadingOverlay.Opacity = 1;

        try
        {
            var newFile = new SendFile
            {
                SendFileName = "nuevo_archivo",
                OutputPath = "ruta",
                ScheduleType = "///",
                ExecutionTime = "00:00",
                Emails = [],
                DayOfWeek = "///",
                DayOfMonth = "///"
            };
            _sendFiles.Add(newFile);

            SendCollection.ItemsSource = null;
            SendCollection.ItemsSource = _sendFiles;


            await Task.Delay(100); // pequeño delay para que la UI se actualice
            if (SendCollection.ItemsSource.Cast<object>().LastOrDefault() is var lastItem && lastItem != null)
            {
                SendCollection.ScrollTo(lastItem, position: ScrollToPosition.End, animate: true);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"No se pudo agregar la tarea: {ex.Message}", "OK");
        }
        finally
        {
            // Ocultar loading con fade out
            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);
            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;
        }
    }
    private void OnExecutionTimeTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (entry.BindingContext is SendFile file)
        {
            var text = entry.Text;
            if (!string.IsNullOrWhiteSpace(text))
            {
                var cleaned = new string([.. text.Where(c => char.IsDigit(c) || c == ':')]);
                if (cleaned != text)
                    entry.Text = cleaned;
            }
        }
    }
    private async void OnEmailsClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is SendFile sendFile)
        {
            var popup = new EmailPickerPopup(sendFile);
            await this.ShowPopupAsync(popup);
            await DisplayAlertAsync("✅ Éxito", "Cambios guardados correctamente.", "OK");
        }
    }
    private void ExecuteSelectedSendFile(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is SendFile sendFile)
        {
            _send.SendOneMail(sendFile);
        }
    }
    private void ExecuteSend(object sender, EventArgs e)
    {
        _send.VerifyMailAutomate();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!_isReturningFromPopup)
        {
            LoadData();
        }
        _isReturningFromPopup = false; // Reiniciar bandera
    }
}