using System.Drawing.Drawing2D;

namespace ClassifierApp.UI;

/// <summary>Model durumunu renkli nokta ve yazıyla gösteren yuvarlak rozet.</summary>
public class StatusBadge : Control
{
    private Color _stateColor = AppTheme.StateIdle;

    public StatusBadge()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        Font = AppTheme.BadgeFont;
        ForeColor = AppTheme.Text;
        Size = new Size(220, 32);
    }

    /// <summary>Rozet yazısını ve nokta rengini birlikte değiştirir.</summary>
    public void SetState(string text, Color color)
    {
        Text = text;
        _stateColor = color;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Background);

        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (GraphicsPath path = GraphicsExtensions.CreateRoundedRectangle(bounds, Height / 2f))
        using (var brush = new SolidBrush(AppTheme.Card))
        using (var pen = new Pen(Color.FromArgb(140, _stateColor)))
        {
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }

        const int dot = 10;
        using (var dotBrush = new SolidBrush(_stateColor))
            g.FillEllipse(dotBrush, 14, (Height - dot) / 2f, dot, dot);

        var textBounds = new Rectangle(14 + dot + 8, 0, Width - (14 + dot + 8) - 10, Height);
        TextRenderer.DrawText(g, Text, Font, textBounds, ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }
}
