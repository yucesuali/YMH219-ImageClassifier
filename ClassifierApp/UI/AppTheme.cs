namespace ClassifierApp.UI;

/// <summary>Uygulamanın koyu zeminli, mor-turuncu vurgulu renkleri ve yazı tipleri.</summary>
internal static class AppTheme
{
    // Zemin ve paneller (hafif morumsu koyu tonlar)
    public static readonly Color Background = Color.FromArgb(17, 14, 26);
    public static readonly Color Card = Color.FromArgb(28, 23, 41);
    public static readonly Color CardBorder = Color.FromArgb(54, 45, 76);
    public static readonly Color ImageBackground = Color.FromArgb(12, 10, 19);
    public static readonly Color ListHeader = Color.FromArgb(36, 30, 52);
    public static readonly Color ListAltRow = Color.FromArgb(32, 27, 47);
    public static readonly Color Track = Color.FromArgb(46, 39, 66);

    // Yazı renkleri
    public static readonly Color Text = Color.FromArgb(238, 234, 246);
    public static readonly Color TextMuted = Color.FromArgb(160, 150, 184);
    public static readonly Color TextDisabled = Color.FromArgb(98, 90, 118);

    // Vurgu renkleri: mordan turuncuya
    public static readonly Color Purple = Color.FromArgb(139, 92, 246);
    public static readonly Color PurpleDeep = Color.FromArgb(109, 40, 217);
    public static readonly Color Magenta = Color.FromArgb(192, 38, 211);
    public static readonly Color Orange = Color.FromArgb(249, 115, 22);
    public static readonly Color Amber = Color.FromArgb(251, 146, 60);
    public static readonly Color ButtonDisabled = Color.FromArgb(40, 34, 56);
    public static readonly Color Selection = Color.FromArgb(70, 52, 118);

    // Durum renkleri
    public static readonly Color StateIdle = Color.FromArgb(140, 130, 160);
    public static readonly Color StateReady = Color.FromArgb(52, 211, 153);
    public static readonly Color StateBusy = Color.FromArgb(251, 146, 60);
    public static readonly Color StateError = Color.FromArgb(248, 113, 113);

    // Yazı tipleri
    public static readonly Font TitleFont = new("Segoe UI Semibold", 16F);
    public static readonly Font SubtitleFont = new("Segoe UI", 9F);
    public static readonly Font CardTitleFont = new("Segoe UI Semibold", 11.5F);
    public static readonly Font NormalFont = new("Segoe UI", 9.75F);
    public static readonly Font SmallFont = new("Segoe UI", 9F);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 10F);
    public static readonly Font BadgeFont = new("Segoe UI Semibold", 9.5F);
    public static readonly Font CaptionFont = new("Segoe UI Semibold", 8.5F);
    public static readonly Font PredictionFont = new("Segoe UI Semibold", 26F);
    public static readonly Font SymbolFont = new("Segoe UI Emoji", 34F);
    public static readonly Font ScoreNameFont = new("Segoe UI Semibold", 10.5F);
    public static readonly Font GaugeValueFont = new("Segoe UI Semibold", 22F);

    /// <summary>Rengi verilen oranda beyaza yaklaştırır (üzerine gelme efekti için).</summary>
    public static Color Lighten(Color color, float amount) => Color.FromArgb(
        color.A,
        (int)(color.R + (255 - color.R) * amount),
        (int)(color.G + (255 - color.G) * amount),
        (int)(color.B + (255 - color.B) * amount));

    /// <summary>Rengi verilen oranda koyulaştırır (basılı efekti için).</summary>
    public static Color Darken(Color color, float amount) => Color.FromArgb(
        color.A,
        (int)(color.R * (1 - amount)),
        (int)(color.G * (1 - amount)),
        (int)(color.B * (1 - amount)));

    /// <summary>İki renk arasında doğrusal geçiş (t: 0–1).</summary>
    public static Color Blend(Color from, Color to, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return Color.FromArgb(
            (int)(from.R + (to.R - from.R) * t),
            (int)(from.G + (to.G - from.G) * t),
            (int)(from.B + (to.B - from.B) * t));
    }
}
