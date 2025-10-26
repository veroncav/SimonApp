namespace SimonSaysApp.Services;

public class ThemeService
{
    const string THEME_KEY = "app_theme";

    public void SetTheme(AppTheme theme)
    {
        Preferences.Set(THEME_KEY, theme == AppTheme.Dark ? "Dark" : "Light");
        Application.Current.UserAppTheme = theme;
    }

    public AppTheme GetTheme()
    {
        var value = Preferences.Get(THEME_KEY, "Light");
        return value == "Dark" ? AppTheme.Dark : AppTheme.Light;
    }
}
