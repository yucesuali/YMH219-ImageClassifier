using ClassifierApp.Core;
using ClassifierApp.UI;

namespace ClassifierApp;

/// <summary>
/// Ana pencere: resim açma ve tahmin, klasör tarama, tahmin geçmişi.
/// İş mantığı Core sınıflarındadır; form yalnızca olayları bağlar ve arayüzü günceller.
/// </summary>
public partial class MainForm : Form
{
    private readonly ClassifierEngine _engine = new();
    private readonly FolderScanner _scanner;
    private readonly HistoryLogger _history = new();

    private CancellationTokenSource? _scanCts;
    private bool _modelReady;
    private bool _modelFailed;
    private bool _busy;
    private bool _scanning;

    public MainForm()
    {
        InitializeComponent();
        _scanner = new FolderScanner(_engine);
        UpdateControls();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        WindowThemeHelper.ApplyDarkTitleBar(this);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await LoadModelAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Tarama sürüyorsa durdurulur; motor Dispose'da kilidi bekler
        _scanCts?.Cancel();
        base.OnFormClosing(e);
    }

    // ---------------- Model ----------------

    private async Task LoadModelAsync()
    {
        try
        {
            // TensorFlow'un açılması birkaç saniye sürebilir; arayüz donmasın
            await Task.Run(() => _engine.Load(ClassifierEngine.DefaultModelPath));
            _modelReady = true;
            resultView.SetClasses(_engine.Labels);
            resultView.Clear("Tahmin için bir resim açın veya klasör tarayın.");
        }
        catch (ClassifierException ex)
        {
            _modelFailed = true;
            resultView.Clear($"{ex.Title}: tahmin yapılamıyor.", isError: true);
            ShowError(ex);
        }
        finally
        {
            UpdateControls();
        }
    }

    // ---------------- Tek resim ----------------

    private async void btnOpenImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Tahmin edilecek resmi seçin",
            Filter = ImageFileValidator.DialogFilter,
            CheckFileExists = true,
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        await PredictImageAsync(dialog.FileName);
    }

    private async Task PredictImageAsync(string path)
    {
        SetBusy(true);
        try
        {
            ShowImage(path);
            resultView.Clear("Tahmin ediliyor…");
            PredictionResult result = await Task.Run(() => _engine.Predict(path));
            resultView.ShowResult(result);
            AddToHistory(result);
        }
        catch (ClassifierException ex)
        {
            resultView.Clear(ex.Title, isError: true);
            ShowError(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Resmi PictureBox'ta gösterir; açılamazsa ClassifierException fırlatır.</summary>
    private void ShowImage(string path)
    {
        Image image;
        try
        {
            image = ImageFileValidator.Load(path);
        }
        catch (ClassifierException)
        {
            SetPicture(null, "Resim açılamadı");
            throw;
        }
        SetPicture(image, $"{Path.GetFileName(path)}  ·  {image.Width}×{image.Height} px");
    }

    private void SetPicture(Image? image, string info)
    {
        Image? old = pictureBox.Image;
        pictureBox.Image = image;
        old?.Dispose();
        imageInfoLabel.Text = info;
        pictureBox.Invalidate();
    }

    // Resim yokken kutunun ortasına yönlendirme yazısı
    private void pictureBox_Paint(object? sender, PaintEventArgs e)
    {
        if (pictureBox.Image != null)
            return;
        TextRenderer.DrawText(e.Graphics,
            "Resim Aç ile bir resim seçin\nveya Klasör Tara ile toplu tahmin yapın",
            AppTheme.NormalFont, pictureBox.ClientRectangle, AppTheme.TextDisabled,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }

    // ---------------- Klasör tarama ----------------

    private async void btnScanFolder_Click(object? sender, EventArgs e)
    {
        // Tarama sürerken aynı buton durdurma işi görür
        if (_scanning)
        {
            _scanCts?.Cancel();
            btnScanFolder.Enabled = false;
            btnScanFolder.Text = "Durduruluyor…";
            return;
        }

        using var dialog = new FolderBrowserDialog
        {
            Description = "Taranacak resim klasörünü seçin",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false,
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        await ScanFolderAsync(dialog.SelectedPath);
    }

    private async Task ScanFolderAsync(string folder)
    {
        string folderName = new DirectoryInfo(folder).Name;
        _scanCts = new CancellationTokenSource();
        _scanning = true;
        SetBusy(true);

        scanList.Items.Clear();
        scanProgressBar.SetProgress(0, 1);
        scanProgressLabel.Text = "0 / 0";
        scanSummaryLabel.Text = $"\"{folderName}\" taranıyor…";

        var progress = new Progress<ScanProgress>(OnScanProgress);
        try
        {
            ScanSummary summary = await _scanner.ScanAsync(folder, progress, _scanCts.Token);
            scanSummaryLabel.Text = BuildSummaryText(folderName, summary);
        }
        catch (ClassifierException ex)
        {
            scanSummaryLabel.Text = ex.Title;
            ShowError(ex);
        }
        finally
        {
            _scanCts.Dispose();
            _scanCts = null;
            _scanning = false;
            SetBusy(false);
        }
    }

    // Her dosyadan sonra: çubuk, sayaç, liste satırı, geçmiş ve canlı önizleme
    private void OnScanProgress(ScanProgress p)
    {
        scanProgressBar.SetProgress(p.Done, p.Total);
        scanProgressLabel.Text = $"{p.Done} / {p.Total}";

        ScanItem item = p.Item;
        ListViewItem row;
        if (item.Result is { } result)
        {
            row = new ListViewItem(new[] { item.FileName, result.Predicted.DisplayName, result.Confidence.ToString("P1") }) { Tag = result };
            AddToHistory(result);
            resultView.ShowResult(result);
            TryShowImage(item.FilePath);
        }
        else
        {
            row = new ListViewItem(new[] { item.FileName, "Okunamadı", item.Error ?? "Hata" }) { UseItemStyleForSubItems = false };
            row.SubItems[1].ForeColor = AppTheme.StateError;
            row.SubItems[2].ForeColor = AppTheme.StateError;
        }

        scanList.Items.Add(row);
        row.EnsureVisible();
    }

    private string BuildSummaryText(string folderName, ScanSummary summary)
    {
        string counts = string.Join("  ·  ", summary.CountsByClass(_engine.Labels).Select(c => $"{c.Label.Name} {c.Count}"));
        string text = $"{folderName}: {counts}";
        if (summary.Failed > 0)
            text += $"  ·  {summary.Failed} hatalı";
        if (summary.Cancelled)
            text += $"  ·  durduruldu ({summary.Items.Count}/{summary.Total})";
        return text;
    }

    private void TryShowImage(string path)
    {
        try
        {
            ShowImage(path);
        }
        catch (ClassifierException)
        {
            // Önizleme açılamazsa tarama sürer; hata zaten listede görünür
        }
    }

    // ---------------- Geçmiş ----------------

    private void AddToHistory(PredictionResult result)
    {
        _history.Add(result);
        var row = new ListViewItem(new[]
        {
            result.Time.ToString("HH:mm:ss"),
            result.FileName,
            result.Predicted.DisplayName,
            result.Confidence.ToString("P1"),
        }) { Tag = result };

        // En yeni kayıt en üstte
        historyList.Items.Insert(0, row);
        historyCountLabel.Text = $"{_history.Count} kayıt";
    }

    private void btnSaveHistory_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            FileName = HistoryLogger.SuggestFileName(),
            OverwritePrompt = true,
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _history.Save(dialog.FileName);
            MessageBox.Show(this, $"{_history.Count} tahmin \"{Path.GetFileName(dialog.FileName)}\" dosyasına kaydedildi.",
                "Geçmiş kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (ClassifierException ex)
        {
            ShowError(ex);
        }
    }

    // Listelerden bir satır seçilince o tahmin yeniden gösterilir (model tekrar çalışmaz)
    private void historyList_SelectedIndexChanged(object? sender, EventArgs e) => ShowSelected(historyList);

    private void scanList_SelectedIndexChanged(object? sender, EventArgs e) => ShowSelected(scanList);

    private void ShowSelected(ListView list)
    {
        if (_busy || list.SelectedItems.Count == 0 || list.SelectedItems[0].Tag is not PredictionResult result)
            return;

        resultView.ShowResult(result);
        try
        {
            ShowImage(result.FilePath);
        }
        catch (ClassifierException)
        {
            // Dosya sonradan silinmiş olabilir; sonuç yine gösterilir
            SetPicture(null, $"{result.FileName} artık açılamıyor");
        }
    }

    // ---------------- Durum ----------------

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UseWaitCursor = busy && !_scanning;
        UpdateControls();
    }

    /// <summary>Butonları ve durum rozetini model/işlem durumuna göre ayarlar.</summary>
    private void UpdateControls()
    {
        btnOpenImage.Enabled = _modelReady && !_busy;
        btnScanFolder.Enabled = _modelReady && (!_busy || _scanning);
        btnScanFolder.Text = _scanning ? "Taramayı Durdur" : "Klasör Tara";
        btnSaveHistory.Enabled = _history.Count > 0 && !_busy;

        if (_scanning)
            statusBadge.SetState("Klasör taranıyor…", AppTheme.StateBusy);
        else if (_busy)
            statusBadge.SetState("Tahmin ediliyor…", AppTheme.StateBusy);
        else if (_modelReady)
            statusBadge.SetState($"Model hazır  ·  {_engine.Labels.Count} sınıf", AppTheme.StateReady);
        else if (_modelFailed)
            statusBadge.SetState("Model yüklenemedi", AppTheme.StateError);
        else
            statusBadge.SetState("Model yükleniyor…", AppTheme.StateBusy);
    }

    private void ShowError(ClassifierException ex) =>
        MessageBox.Show(this, ex.Message, ex.Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
