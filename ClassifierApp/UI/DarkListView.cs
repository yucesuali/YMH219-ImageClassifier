using System.Runtime.InteropServices;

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

    private bool _scaled;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        WindowThemeHelper.ApplyDarkListView(this);

        // Sütun genişlikleri ve satır yüksekliği ekran ölçeğine göre bir kez büyütülür
        if (!_scaled)
        {
            _scaled = true;
            foreach (ColumnHeader column in Columns)
                column.Width = LogicalToDeviceUnits(column.Width);
            // Satır yüksekliğini artırmanın yolu: boş, yüksek bir küçük resim listesi
            SmallImageList = new ImageList { ImageSize = new Size(1, LogicalToDeviceUnits(26)) };
        }
        FillLastColumn();
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        // Koyu tema satırların altındaki boş alana sütun çizgileri çiziyor; o alan düz boyanır
        if (m.Msg == WM_PAINT)
            PaintEmptyArea();
    }

    private const int WM_PAINT = 0x000F;

    private void PaintEmptyArea()
    {
        int top = Items.Count > 0 ? Items[^1].Bounds.Bottom : HeaderHeight();
        if (top < 0 || top >= ClientSize.Height)
            return;
        using Graphics g = CreateGraphics();
        using var brush = new SolidBrush(BackColor);
        g.FillRectangle(brush, 0, top, ClientSize.Width, ClientSize.Height - top);
    }

    // Liste boşken başlığın alt kenarı, ilk satırın olacağı yerdir
    private int HeaderHeight()
    {
        IntPtr header = SendMessage(Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
        return header != IntPtr.Zero && GetClientRect(header, out RECT r) ? r.Bottom - r.Top : 0;
    }

    private const int LVM_GETHEADER = 0x1000 + 31;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hwnd, out RECT rect);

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
        // Dikey kaydırma çubuğu sonradan çıkınca yatay çubuk oluşmasın diye onun payı ayrılır
        int width = Width - others - SystemInformation.VerticalScrollBarWidth - 2;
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
