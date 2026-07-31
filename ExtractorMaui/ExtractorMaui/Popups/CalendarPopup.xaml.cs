using CommunityToolkit.Maui.Views;

namespace ExtractorMaui.Popups;

public partial class CalendarPopup : Popup
{
    public string DiaSeleccionado { get; private set; }

    public CalendarPopup(string diaActual)
    {
        InitializeComponent();
        MonthLabel.Text = $"📅 {DateTime.Now:MMMM yyyy}";
        BuildCalendar(diaActual);
    }

    private void BuildCalendar(string diaActual)
    {
        int diasEnMes = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);

        // Columnas con ancho proporcional
        for (int c = 0; c < 7; c++)
            DaysGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        int filas = (int)Math.Ceiling(diasEnMes / 7.0);
        for (int r = 0; r < filas; r++)
            DaysGrid.RowDefinitions.Add(new RowDefinition { Height = 40 });

        for (int d = 1; d <= diasEnMes; d++)
        {
            int dia = d;
            int col = (d - 1) % 7;
            int row = (d - 1) / 7;

            var btn = new Button
            {
                Text = dia.ToString(),
                BackgroundColor = diaActual == dia.ToString()
                    ? Color.FromArgb("#6200EE")
                    : Color.FromArgb("#2D2D2D"),
                TextColor = Colors.White,
                CornerRadius = 8,
                FontSize = 13,
                // Opción 1: Centrar el contenido del botón
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                WidthRequest = 40,
                HeightRequest = 40,
                Padding = new Thickness(0)
            };

            btn.Clicked += async (s, e) =>
            {
                DiaSeleccionado = dia.ToString();
                await CloseAsync();
            };

            DaysGrid.Add(btn, col, row);
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
        => await CloseAsync();
}