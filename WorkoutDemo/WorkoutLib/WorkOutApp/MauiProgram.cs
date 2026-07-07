using Microsoft.Extensions.Logging;

using WorkoutTimers.App.Views;
using WorkoutTimers.Lib.Services;
using WorkoutTimers.Lib.ViewModels;

namespace WorkOutApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IIntervalService, InMemoryIntervalService>()
                .AddSingleton<RegularIntervalsModel>()
                .AddTransient<NewRegularIntervalModel>()
                .AddSingleton<StaggeredIntervalsModel>()
                .AddTransient<NewStaggeredIntervalModel>()
                .AddSingleton<SettingsModel>()
                .AddSingleton<StaggeredIntervals>()
                .AddSingleton<RegularIntervals>()
                .AddTransient<NewStaggeredInterval>()
                .AddTransient<NewRegularInterval>()
                .AddSingleton<Settings>()
                .AddSingleton<MyTask>()
                .AddTransient<MyTask>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
