using System.Drawing.Drawing2D;

namespace ClassifierApp.UI;

/// <summary>
/// Güven yüzdesini gösteren, kodla çizilmiş dairesel gösterge.
/// Gri halka üzerinde mor→turuncu degrade yay; ortada yüzde yazısı.
/// Değer değişince yay kısa bir animasyonla yeni değere ilerler.
/// </summary>
public class ConfidenceGauge : Control
{
    private const float Thickness = 14f;

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
    private float? _target;
    private float _shown;

    public ConfidenceGauge()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = AppTheme.Card;
        Size = new Size(170, 170);
        _timer.Tick += (_, _) => Animate();
    }

    /// <summary>Gösterilecek güven (0–1); null ise gösterge boş kalır.</summary>
    public float? Value
    {
        get => _target;
        set
        {
            _target = value.HasValue ? Math.Clamp(value.Value, 0f, 1f) : null;
            if (_target == null)
            {
                _shown = 0;
                _timer.Stop();
                Invalidate();
            }
            else
            {
                _timer.Start();
            }
        }
    }

    // Gösterilen değeri hedefe doğru yumuşakça yaklaştır
    private void Animate()
    {
        float target = _target ?? 0f;
        _shown += (target - _shown) * 0.18f;
        if (Math.Abs(target - _shown) < 0.002f)
        {
            _shown = target;
            _timer.Stop();
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        float size = Math.Min(Width, Height) - Thickness - 2;
        var ring = new RectangleF((Width - size) / 2f, (Height - size) / 2f, size, size);

        // Arka halka
        using (var trackPen = new Pen(AppTheme.Track, Thickness))
            g.DrawEllipse(trackPen, ring);

        // Değer yayı: saat 12'den başlayıp saat yönünde
        float sweep = 360f * _shown;
        if (_target.HasValue && sweep > 0.5f)
        {
            using var gradient = new LinearGradientBrush(ring, AppTheme.Purple, AppTheme.Orange, 45f);
            using var arcPen = new Pen(gradient, Thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(arcPen, ring, -90f, Math.Min(sweep, 359.9f));
        }

        // Ortadaki yazılar: yükseklikler ölçülüp iki satır birlikte ortalanır (DPI'dan bağımsız)
        string valueText = _target.HasValue ? _shown.ToString("P1") : "—";
        const TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding;
        Size valueSize = TextRenderer.MeasureText(g, valueText, AppTheme.GaugeValueFont, Size.Empty, flags);
        Size captionSize = TextRenderer.MeasureText(g, "güven", AppTheme.SmallFont, Size.Empty, flags);
        int top = (Height - valueSize.Height - captionSize.Height) / 2;
        TextRenderer.DrawText(g, valueText, AppTheme.GaugeValueFont,
            new Rectangle(0, top, Width, valueSize.Height), AppTheme.Text, flags);
        TextRenderer.DrawText(g, "güven", AppTheme.SmallFont,
            new Rectangle(0, top + valueSize.Height, Width, captionSize.Height), AppTheme.TextMuted, flags);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }
}
