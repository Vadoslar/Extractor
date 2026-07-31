using CommunityToolkit.Mvvm.Messaging;
using ExtractorMaui.Functions.Data;
using ExtractorMaui.Messages;
using ExtractorMaui.Models;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using Animation = SkiaSharp.Skottie.Animation;

namespace ExtractorMaui.Pages;

public partial class Logs : ContentPage
{
    private List<Log> _logs = [];
    private readonly LogsFunctions _functions = new();

    private Animation _animation;
    private DateTime _startTime;
    public Logs()
    {
        InitializeComponent();
        OSPicker.ItemsSource = new List<string>
        {
            "TODOS","Windows", "Linux", "macOS", "Unknown OS"
        };
        if (OSPicker.ItemsSource.Count > 0)
            OSPicker.SelectedIndex = 0;

        ProcesoPicker.ItemsSource = new List<string>
        {
            "TODOS","VBS", "MOVE", "EMAIL", "CHECK", "DELETE", "SMARTSHEET"
        };
        if (ProcesoPicker.ItemsSource.Count > 0)
            ProcesoPicker.SelectedIndex = 0;

        EstatusPicker.ItemsSource = new List<string>
        {
            "TODOS","SUCCESS", "ERROR"
        };
        if (EstatusPicker.ItemsSource.Count > 0)
            EstatusPicker.SelectedIndex = 0;

        InitLottie();
        LoadData();

        WeakReferenceMessenger.Default.Register<LogDataChangedMessage>(this, (r, m) =>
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
            LogsCollection.IsVisible = false;

            // Simula carga (opcional si es muy rápido)
            await Task.Delay(600);

            _logs = _functions.LoadJson();
            _logs = _logs.Where(x => x.Date.Value.Date == DateTime.Now.Date).ToList();
            LogsCollection.ItemsSource = _logs;

            await LoadingOverlay.FadeToAsync(0, 300, Easing.CubicOut);

            LoadingOverlay.IsVisible = false;
            LoadingOverlay.Opacity = 1;

            EstatusPicker.SelectedIndex = 0;
            ProcesoPicker.SelectedIndex = 0;
            OSPicker.SelectedIndex = 0;
            IP.Text = string.Empty;
            DatePicker.Date = DateTime.Now;
            Description.Text = string.Empty;

            LogsCollection.IsVisible = true;
        }
        catch (Exception ex)
        {
            LoadingOverlay.IsVisible = false;

            await DisplayAlertAsync("Error", $"No se pudo cargar:\n{ex.Message}", "OK");
        }
    }
    public void SearchbyDescription(object sender, EventArgs e)
    {
        ApplyFilters();
    }
    public void SearchbyDate(object sender, EventArgs e)
    {
        ApplyFilters();
    }
    private void SearchbyIP(object sender, EventArgs e)
    {
        ApplyFilters();
    }
    private void SearchbyOS(object sender, EventArgs e)
    {
        ApplyFilters();
    }
    private void SearchbyProcess(object sender, EventArgs e)
    {
        ApplyFilters();
    }
    private void SearchbyStatus(object sender, EventArgs e)
    {
        ApplyFilters();
    }
    private void ApplyFilters()
    {
        List<Log> logs = _functions.LoadJson();
        IEnumerable<Log> resultado = logs;
        if (Description.Text != null)
        {
            string desc = Description.Text.ToString();
            resultado = resultado.Where(l =>
            l.Action != null &&
            l.Action.Contains(desc, StringComparison.OrdinalIgnoreCase));
        }
        if (DatePicker.Date != default)
        {
            DateTime fecha = DatePicker.Date.Value.Date;

            resultado = resultado.Where(l =>
                l.Date is DateTime d && d.Date == fecha);
        }
        if (IP.Text != null)
        {
            string ip = IP.Text.ToString();
            resultado = resultado.Where(l =>
            l.IP != null &&
            l.IP.Contains(ip, StringComparison.OrdinalIgnoreCase));
        }
        if (OSPicker.SelectedItem != null)
        {
            string os = OSPicker.SelectedItem.ToString();
            if (os == "TODOS")
            {
                resultado = resultado.Where(l => !String.IsNullOrEmpty(l.OS));
            }
            else
            {
                resultado = resultado.Where(l => l.OS == os);
            }
        }
        if (ProcesoPicker.SelectedItem != null)
        {
            string proceso = ProcesoPicker.SelectedItem.ToString();
            if (proceso == "TODOS")
            {
                resultado = resultado.Where(l => !String.IsNullOrEmpty(l.Type));
            }
            else
            {
                resultado = resultado.Where(l => l.Type == proceso);
            }
        }
        if (EstatusPicker.SelectedItem != null)
        {
            string status = EstatusPicker.SelectedItem.ToString();

            if (status == "TODOS")
            {
                resultado = resultado.Where(l => !String.IsNullOrEmpty(l.Status));
            }
            else
            {
                resultado = resultado.Where(l => l.Status == status);
            }
        }
        LogsCollection.ItemsSource = resultado.ToList();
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
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }
}