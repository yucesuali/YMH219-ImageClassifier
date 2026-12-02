namespace ClassifierApp.UI;

/// <summary>
/// Koyu temalı ayrıntı listesi: başlık ve satırlar kendimiz çizilir,
/// satırlar sırayla hafif farklı tonda gösterilir, son sütun boşluğu doldurur.
/// Alt öğelerin ForeColor değeri korunur (ör. hata satırları kırmızı).
/// </summary>
public class DarkListView : ListView
{
    public DarkListView()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        OwnerDraw = true;
        View = View.Details;
        FullRowSelect = true;
        MultiSelect = false;
        HideSelection = false;
        HeaderStyle = ColumnHeaderStyle.Nonclickable;
        BorderStyle = BorderStyle.None;
        BackColor = AppTheme.Card;
        ForeColor = AppTheme.Text;
        Font = AppTheme.NormalFont;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        WindowThemeHelper.ApplyDarkListView(this);
        FillLastColumn();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        FillLastColumn();
    }

    // Son sütunu kalan genişliğe yay; böylece başlığın sağında açık renkli boşluk kalmaz
    private void FillLastColumn()
    {
        if (Columns.Count == 0)
            return;
        int others = 0;
        for (int i = 0; i < Columns.Count - 1; i++)
            others += Columns[i].Width;
        int width = ClientSize.Width - others;
        if (width > 40)
            Columns[^1].Width = width;
    }

    protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
    {
        using (var brush = new SolidBrush(AppTheme.ListHeader))
            e.Graphics.FillRectangle(brush, e.Bounds);
        using (var pen = new Pen(AppTheme.CardBorder))
            e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

        var textBounds = Rectangle.Inflate(e.Bounds, -6, 0);
        TextRenderer.DrawText(e.Graphics, e.Header?.Text, AppTheme.CaptionFont, textBounds, AppTheme.TextMuted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | Align(e.Header?.TextAlign));
    }

    protected override void OnDrawItem(DrawListViewItemEventArgs e)
    {
        // Satırlar alt öğe bazında çizilir
        e.DrawDefault = false;
    }

    protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
    {
        if (e.Item == null || e.SubItem == null)
            return;

        Color back = e.Item.Selected ? AppTheme.Selection
            : e.ItemIndex % 2 == 1 ? AppTheme.ListAltRow : BackColor;
        using (var brush = new SolidBrush(back))
            e.Graphics.FillRectangle(brush, e.Bounds);

        Color fore = e.SubItem.ForeColor == SystemColors.WindowText ? ForeColor : e.SubItem.ForeColor;
        var textBounds = Rectangle.Inflate(e.Bounds, -6, 0);
        TextRenderer.DrawText(e.Graphics, e.SubItem.Text, Font, textBounds, fore,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
            Align(Columns[e.ColumnIndex].TextAlign));
    }

    private static TextFormatFlags Align(HorizontalAlignment? alignment) => alignment switch
    {
        HorizontalAlignment.Right => TextFormatFlags.Right,
        HorizontalAlignment.Center => TextFormatFlags.HorizontalCenter,
        _ => TextFormatFlags.Left,
    };
}
