using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.Messaging;
using ExtractorMaui.Functions.Data;
using ExtractorMaui.Functions.Execute;
using ExtractorMaui.Messages;
using ExtractorMaui.Models;
using ExtractorMaui.Popups;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using Animation = SkiaSharp.Skottie.Animation;

namespace ExtractorMaui.Pages;

public partial class Move : ContentPage
{

    private List<MoveFile> _moveFiles = [];
    private readonly MoveFunctions _functions = new();
    private readonly CopyFiles _copy = new();
    private readonly LogsFunctions _logs = new();

    private Animation _animation;
    private DateTime _startTime;
    private bool _isReturningFromPopup = false;

    public Move()
	{
        InitializeComponent();
        InitLottie();
        
        try
        {
            LoadData();
            _logs.SaveJson("Archivos MOVE cargados exitosamente", "MOVE", "SUCCESS");
        }
        catch
        {

        }
        WeakReferenceMessenger.Default.Register<MoveDataChangedMessage>(this, (r, m) =>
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
            MoveCollection.IsVisible = false;

            // Simula carga (opcional si es muy rápido)
            await Task.Delay(600);

            _moveFiles = _functions.LoadJson();
            MoveCollection.ItemsSource = _moveFiles;

            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);

            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;

            MoveCollection.IsVisible = true;
        }
        catch (Exception ex)
        {
            LoadingOverlay.IsVisible = false;

            _logs.SaveJson("No se pudieron cargar los archivos MOVE: " + ex.Message, "MOVE", "ERROR");
        }
    }
    private async void OnDayOfMonthClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is MoveFile file)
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

            var response = await Task.Run(() => _functions.SaveJson(_moveFiles));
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
        var moveFile = button?.CommandParameter as MoveFile;
        if (moveFile == null) return;

        bool confirm = await DisplayAlertAsync("Eliminar",
            $"¿Eliminar la tarea '{moveFile.MoveFileName}'?",
            "Sí", "No");
        if (!confirm) 
        {
            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);
            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;
            return;
        } 

        var originalFile = moveFile;

        try
        {
            _moveFiles.Remove(moveFile);

            MoveCollection.ItemsSource = null;
            MoveCollection.ItemsSource = _moveFiles;

            var result = await Task.Run(() => _functions.SaveJson(_moveFiles));
            bool success = result.ContainsKey(true);

            if (success)
            {
                await DisplayAlertAsync("Éxito", "Tarea eliminada correctamente", "OK");
            }
            else
            {
                _moveFiles.Add(originalFile);
                MoveCollection.ItemsSource = null;
                MoveCollection.ItemsSource = _moveFiles;
                await DisplayAlertAsync("Error", $"No se pudo eliminar: {result[false]}", "OK");
            }
        }
        catch (Exception ex)
        {
            if (!_moveFiles.Contains(originalFile))
            {
                _moveFiles.Add(originalFile);
                MoveCollection.ItemsSource = null;
                MoveCollection.ItemsSource = _moveFiles;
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
            var newFile = new MoveFile
            {
                Status = false,
                MoveFileName = "nuevo_archivo",
                OriginalPath = "ruta",
                DestinyPath = "ruta",
                ScheduleType = "///",
                ExecutionTime = "00:00",
                DayOfWeek = "///",
                DayOfMonth = "///"
            };
            _moveFiles.Add(newFile);

            MoveCollection.ItemsSource = null;
            MoveCollection.ItemsSource = _moveFiles;


            await Task.Delay(100); // pequeño delay para que la UI se actualice
            if (MoveCollection.ItemsSource.Cast<object>().LastOrDefault() is var lastItem && lastItem != null)
            {
                MoveCollection.ScrollTo(lastItem, position: ScrollToPosition.End, animate: true);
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
        if (entry.BindingContext is MoveFile file)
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
    private void ExecuteSelectedMoveFile(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is MoveFile moveFile)
        {
            _copy.CopyArchive(Path.Combine(moveFile.DestinyPath, moveFile.MoveFileName), 
                              Path.Combine(moveFile.DestinyPath, moveFile.MoveFileName), 
                              moveFile.MoveFileName.Substring(0,moveFile.MoveFileName.LastIndexOf('.')), 
                              moveFile.MoveFileName);  
        }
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