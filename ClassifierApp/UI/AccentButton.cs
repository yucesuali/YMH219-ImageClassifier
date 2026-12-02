using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ClassifierApp.UI;

/// <summary>
/// Köşeleri yuvarlatılmış, mor-turuncu degrade dolgulu buton.
/// Üzerine gelince açılır, basılınca koyulaşır, pasifken gri görünür.
/// </summary>
public class AccentButton : Button
{
    private const int CornerRadius = 8;

    private bool _hover;
    private bool _pressed;
    private Color _accent = AppTheme.Purple;
    private Color _accentEnd = AppTheme.PurpleDeep;

    public AccentButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        ForeColor = Color.White;
        Font = AppTheme.ButtonFont;
        Cursor = Cursors.Hand;
    }

    /// <summary>Degradenin sol (başlangıç) rengi.</summary>
    [Category("Appearance")]
    public Color Accent
    {
        get => _accent;
        set { _accent = value; Invalidate(); }
    }

    /// <summary>Degradenin sağ (bitiş) rengi.</summary>
    [Category("Appearance")]
    public Color AccentEnd
    {
        get => _accentEnd;
        set { _accentEnd = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        // Pasif butonda el imleci gösterilmez
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        if (!Enabled)
        {
            _hover = false;
            _pressed = false;
        }
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Background);

        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(bounds, CornerRadius))
        {
            if (Enabled)
            {
                (Color start, Color end) = GetFillColors();
                using var brush = new LinearGradientBrush(bounds, start, end, LinearGradientMode.Horizontal);
                g.FillPath(brush, path);
            }
            else
            {
                using var brush = new SolidBrush(AppTheme.ButtonDisabled);
                using var pen = new Pen(AppTheme.CardBorder);
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }

        // Klavye ile odaklanınca ince bir iç çerçeve
        if (Focused && ShowFocusCues && Enabled)
        {
            var inner = RectangleF.Inflate(bounds, -3, -3);
            using GraphicsPath focusPath = GraphicsExtensions.CreateRoundedRectangle(inner, CornerRadius - 2);
            using var focusPen = new Pen(Color.FromArgb(160, Color.White)) { DashStyle = DashStyle.Dot };
            g.DrawPath(focusPen, focusPath);
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle,
            Enabled ? ForeColor : AppTheme.TextDisabled,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    // Duruma göre (basılı / üzerinde / normal) degrade renkleri
    private (Color, Color) GetFillColors()
    {
        if (_pressed)
            return (AppTheme.Darken(_accent, 0.15f), AppTheme.Darken(_accentEnd, 0.15f));
        if (_hover)
            return (AppTheme.Lighten(_accent, 0.15f), AppTheme.Lighten(_accentEnd, 0.15f));
        return (_accent, _accentEnd);
    }
}
