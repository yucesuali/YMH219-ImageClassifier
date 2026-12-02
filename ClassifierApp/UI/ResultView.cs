using ClassifierApp.Core;

namespace ClassifierApp.UI;

/// <summary>
/// Sonuç kartının içeriği: tahmin edilen sınıf (simgesiyle), dairesel güven göstergesi
/// ve her sınıf için olasılık çubuğu. Satırlar modeldeki sınıflara göre oluşturulur.
/// </summary>
public class ResultView : UserControl
{
    private const int RowHeight = 46;

    private readonly Label _caption = CreateLabel("TAHMİN", AppTheme.CaptionFont, AppTheme.TextMuted);
    private readonly Label _symbol = CreateLabel(string.Empty, AppTheme.SymbolFont, AppTheme.Amber);
    private readonly Label _prediction = CreateLabel("—", AppTheme.PredictionFont, AppTheme.Text);
    private readonly Label _detail = CreateLabel(string.Empty, AppTheme.SmallFont, AppTheme.TextMuted);
    private readonly ConfidenceGauge _gauge = new();
    private readonly Label _scoresCaption = CreateLabel("SINIF OLASILIKLARI", AppTheme.CaptionFont, AppTheme.TextMuted);
    private readonly List<ScoreRow> _rows = new();

    public ResultView()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        BackColor = AppTheme.Card;
        ForeColor = AppTheme.Text;
        _detail.AutoEllipsis = true;
        _prediction.AutoEllipsis = true;
        Controls.AddRange(new Control[] { _caption, _symbol, _prediction, _detail, _gauge, _scoresCaption });
        Clear("Tahmin için bir resim açın.");
    }

    /// <summary>Modeldeki sınıflar için olasılık satırlarını oluşturur.</summary>
    public void SetClasses(IReadOnlyList<ClassLabel> labels)
    {
        foreach (ScoreRow row in _rows)
            row.Dispose(Controls);
        _rows.Clear();

        foreach (ClassLabel label in labels)
        {
            var row = new ScoreRow(label);
            row.AddTo(Controls);
            _rows.Add(row);
        }
        PerformLayout();
    }

    /// <summary>Tahmin sonucunu gösterir.</summary>
    public void ShowResult(PredictionResult result)
    {
        _symbol.Text = result.Predicted.Symbol;
        _prediction.Text = result.Predicted.Name;
        _prediction.ForeColor = AppTheme.Text;
        _detail.Text = $"{result.FileName}  ·  {result.Time:HH:mm:ss}";
        _detail.ForeColor = AppTheme.TextMuted;   // önceki hata renginden kalmasın
        _gauge.Value = result.Confidence;

        foreach (ScoreRow row in _rows)
        {
            float p = result.Scores.FirstOrDefault(s => s.Label.Key == row.Label.Key)?.Probability ?? 0f;
            row.Show(p, row.Label.Key == result.Predicted.Key);
        }
    }

    /// <summary>Sonucu temizler ve kısa bir bilgi yazısı gösterir.</summary>
    public void Clear(string message, bool isError = false)
    {
        _symbol.Text = string.Empty;
        _prediction.Text = "—";
        _prediction.ForeColor = AppTheme.TextMuted;
        _detail.Text = message;
        _detail.ForeColor = isError ? AppTheme.StateError : AppTheme.TextMuted;
        _gauge.Value = null;
        foreach (ScoreRow row in _rows)
            row.Show(0f, false);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        int w = ClientSize.Width;
        int gaugeSize = Math.Clamp(Math.Min(w / 2 - 20, 190), 120, 190);

        // Üst kısım: solda tahmin, sağda gösterge
        _gauge.SetBounds(w - gaugeSize, 4, gaugeSize, gaugeSize);
        int left = w - gaugeSize - 12;
        _caption.SetBounds(0, 6, left, 18);
        _symbol.SetBounds(0, 30, 70, 66);
        _prediction.SetBounds(70, 38, Math.Max(40, left - 70), 54);
        _detail.SetBounds(0, 108, left, 40);

        // Alt kısım: olasılık satırları
        int y = Math.Max(_gauge.Bottom, _detail.Bottom) + 14;
        _scoresCaption.SetBounds(0, y, w, 18);
        y += 26;
        foreach (ScoreRow row in _rows)
        {
            row.Layout(0, y, w);
            y += RowHeight;
        }
    }

    private static Label CreateLabel(string text, Font font, Color color) => new()
    {
        Text = text,
        Font = font,
        ForeColor = color,
        BackColor = Color.Transparent,
        AutoSize = false,
        UseMnemonic = false,
        TextAlign = ContentAlignment.MiddleLeft,
    };

    /// <summary>Tek sınıfın satırı: ad, olasılık çubuğu ve yüzde.</summary>
    private sealed class ScoreRow
    {
        private readonly Label _name;
        private readonly Label _percent;
        private readonly GradientProgressBar _bar = new() { Muted = true };

        public ScoreRow(ClassLabel label)
        {
            Label = label;
            _name = CreateLabel($"{label.Symbol}  {label.Name}".Trim(), AppTheme.ScoreNameFont, AppTheme.Text);
            _percent = CreateLabel("%0,0", AppTheme.ScoreNameFont, AppTheme.TextMuted);
            _percent.TextAlign = ContentAlignment.MiddleRight;
        }

        public ClassLabel Label { get; }

        public void AddTo(Control.ControlCollection controls) =>
            controls.AddRange(new Control[] { _name, _bar, _percent });

        public void Layout(int x, int y, int width)
        {
            _name.SetBounds(x, y, width - 80, 22);
            _percent.SetBounds(x + width - 80, y, 80, 22);
            _bar.SetBounds(x, y + 24, width, 12);
        }

        public void Show(float probability, bool isTop)
        {
            _bar.Muted = !isTop;
            _bar.SetFraction(probability);
            _percent.Text = probability.ToString("P1");
            _percent.ForeColor = isTop ? AppTheme.Amber : AppTheme.TextMuted;
        }

        public void Dispose(Control.ControlCollection controls)
        {
            foreach (Control c in new Control[] { _name, _bar, _percent })
            {
                controls.Remove(c);
                c.Dispose();
            }
        }
    }
}
