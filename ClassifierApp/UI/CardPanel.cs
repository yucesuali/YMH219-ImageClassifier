using System.Drawing.Drawing2D;

namespace ClassifierApp.UI;

/// <summary>Köşeleri yuvarlatılmış, ince çerçeveli kart paneli.</summary>
public class CardPanel : Panel
{
    private const int CornerRadius = 12;

    public CardPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = AppTheme.Card;
        ForeColor = AppTheme.Text;
        Padding = new Padding(16, 12, 16, 14);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Background);

        var bounds = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(bounds, CornerRadius);
        using var brush = new SolidBrush(BackColor);
        using var pen = new Pen(AppTheme.CardBorder, 1.2f);
        g.FillPath(brush, path);
        g.DrawPath(pen, path);
    }
}
