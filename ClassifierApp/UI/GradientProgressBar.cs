using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ClassifierApp.UI;

/// <summary>
/// Mor→turuncu degrade dolgulu, yuvarlak uçlu ProgressBar.
/// Hem sınıf olasılıkları hem de klasör tarama ilerlemesi için kullanılır.
/// </summary>
public class GradientProgressBar : ProgressBar
{
    private bool _muted;

    public GradientProgressBar()
    {
        // Yerel çizim yerine kendi OnPaint metodumuz kullanılır
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Maximum = 1000;
        Height = 12;
    }

    /// <summary>true ise dolgu soluk mor çizilir (en olası olmayan sınıflar için).</summary>
    [Category("Appearance")]
    [DefaultValue(false)]
    public bool Muted
    {
        get => _muted;
        set { _muted = value; Invalidate(); }
    }

    /// <summary>Doluluk oranını 0–1 arasında ayarlar.</summary>
    public void SetFraction(double fraction)
    {
        Maximum = 1000;
        Value = (int)Math.Round(Math.Clamp(fraction, 0, 1) * 1000);
        Invalidate();
    }

    /// <summary>İlerlemeyi "kaçıncı / toplam" olarak ayarlar.</summary>
    public void SetProgress(int done, int total)
    {
        Maximum = Math.Max(1, total);
        Value = Math.Clamp(done, 0, Maximum);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Card);

        float radius = Height / 2f;
        var track = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (GraphicsPath trackPath = GraphicsExtensions.CreateRoundedRectangle(track, radius))
        using (var trackBrush = new SolidBrush(AppTheme.Track))
            g.FillPath(trackBrush, trackPath);

        double fraction = Maximum > Minimum ? (double)(Value - Minimum) / (Maximum - Minimum) : 0;
        float fillWidth = (float)(track.Width * fraction);
        if (fillWidth < 1f)
            return;

        // Çok küçük değerlerde bile yuvarlak uç görünsün
        var fill = new RectangleF(track.X, track.Y, Math.Max(fillWidth, track.Height), track.Height);
        using GraphicsPath fillPath = GraphicsExtensions.CreateRoundedRectangle(fill, radius);
        using Brush brush = _muted
            ? new SolidBrush(Color.FromArgb(150, AppTheme.Purple))
            : new LinearGradientBrush(new RectangleF(track.X, 0, track.Width + 1, Height),
                AppTheme.Purple, AppTheme.Orange, LinearGradientMode.Horizontal);
        g.FillPath(brush, fillPath);
    }
}
