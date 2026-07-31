using CommunityToolkit.Maui;
using ExtractorMaui.Pages;
using ExtractorMaui.Services;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace ExtractorMaui
{
    public static class MauiProgramExtensions
    {
        public static MauiAppBuilder UseSharedMauiApp(this MauiAppBuilder builder)
        {
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<TimersStatusService>();
            builder.Services.AddSingleton<TimerControlService>();

            builder.Services.AddTransient<AppShell>();
            builder.Services.AddTransient<VBS>();
            builder.Services.AddTransient<Move>();



            return builder;
        }
    }
}
