namespace BanGachApp;

/// <summary>
/// Central place for the color palette / typography so the whole app
/// looks consistent. Change values here to re-theme the app.
/// </summary>
public static class Theme
{
    // Base surfaces
    public static readonly Color Background = ColorTranslator.FromHtml("#F3F4F8");
    public static readonly Color CardBackground = Color.White;
    public static readonly Color Border = ColorTranslator.FromHtml("#E7E8F0");

    // Sidebar
    public static readonly Color SidebarBackground = ColorTranslator.FromHtml("#171A2B");
    public static readonly Color SidebarText = ColorTranslator.FromHtml("#AEB1C7");
    public static readonly Color SidebarTextActive = Color.White;
    public static readonly Color SidebarActiveBg = ColorTranslator.FromHtml("#2A2E45");

    // Brand
    public static readonly Color Primary = ColorTranslator.FromHtml("#5B5FEF");
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#4548C9");
    public static readonly Color Danger = ColorTranslator.FromHtml("#E4483D");

    // Text
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1E2130");
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#8A8DA3");

    // Accent set (used for stat cards / charts)
    public static readonly Color Blue = ColorTranslator.FromHtml("#4F8CF7");
    public static readonly Color Green = ColorTranslator.FromHtml("#38C793");
    public static readonly Color Orange = ColorTranslator.FromHtml("#F5A524");
    public static readonly Color Purple = ColorTranslator.FromHtml("#9B6BF2");

    public static Font Font(float size, FontStyle style = FontStyle.Regular)
        => new("Segoe UI", size, style, GraphicsUnit.Point);

    public static Color WithAlpha(Color c, int alpha) => Color.FromArgb(alpha, c.R, c.G, c.B);
}
