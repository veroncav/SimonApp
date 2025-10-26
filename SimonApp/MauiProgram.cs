using SimonApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddSingleton<FileService>();
        builder.Services.AddSingleton<SoundService>();
        builder.Services.AddSingleton<ThemeService>();

        builder.Services.AddSingleton<GameViewModel>();
        builder.Services.AddTransient<ResultsViewModel>();

        builder.Services.AddSingleton<GamePage>();
        builder.Services.AddTransient<ResultsPage>();

        return builder.Build();
    }
}
