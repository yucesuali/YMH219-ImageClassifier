using ClassifierApp.UI;

namespace ClassifierApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _engine.Dispose();
            pictureBox.Image?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        topBar = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        btnOpenImage = new AccentButton();
        btnScanFolder = new AccentButton();
        statusBadge = new StatusBadge();
        middleLayout = new TableLayoutPanel();
        imageCard = new CardPanel();
        pictureBox = new PictureBox();
        imageInfoLabel = new Label();
        imageTitleLabel = new Label();
        resultCard = new CardPanel();
        resultView = new ResultView();
        resultTitleLabel = new Label();
        bottomLayout = new TableLayoutPanel();
        historyCard = new CardPanel();
        historyList = new DarkListView();
        colHistoryTime = new ColumnHeader();
        colHistoryFile = new ColumnHeader();
        colHistoryLabel = new ColumnHeader();
        colHistoryConfidence = new ColumnHeader();
        historyHeader = new Panel();
        historyTitleLabel = new Label();
        historyCountLabel = new Label();
        btnSaveHistory = new AccentButton();
        scanCard = new CardPanel();
        scanList = new DarkListView();
        colScanFile = new ColumnHeader();
        colScanLabel = new ColumnHeader();
        colScanConfidence = new ColumnHeader();
        scanProgressPanel = new Panel();
        scanProgressBar = new GradientProgressBar();
        scanProgressLabel = new Label();
        scanHeader = new Panel();
        scanTitleLabel = new Label();
        scanSummaryLabel = new Label();
        rootLayout.SuspendLayout();
        topBar.SuspendLayout();
        middleLayout.SuspendLayout();
        imageCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
        resultCard.SuspendLayout();
        bottomLayout.SuspendLayout();
        historyCard.SuspendLayout();
        historyHeader.SuspendLayout();
        scanCard.SuspendLayout();
        scanProgressPanel.SuspendLayout();
        scanHeader.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout: üst çubuk, orta (resim + sonuç), alt (geçmiş + tarama)
        //
        rootLayout.BackColor = AppTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(topBar, 0, 0);
        rootLayout.Controls.Add(middleLayout, 0, 1);
        rootLayout.Controls.Add(bottomLayout, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(14, 10, 14, 14);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
        rootLayout.Size = new Size(1280, 860);
        rootLayout.TabIndex = 0;
        //
        // topBar
        //
        topBar.BackColor = AppTheme.Background;
        topBar.Controls.Add(titleLabel);
        topBar.Controls.Add(subtitleLabel);
        topBar.Controls.Add(btnOpenImage);
        topBar.Controls.Add(btnScanFolder);
        topBar.Controls.Add(statusBadge);
        topBar.Dock = DockStyle.Fill;
        topBar.Margin = new Padding(0);
        topBar.Name = "topBar";
        topBar.Size = new Size(1252, 64);
        topBar.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = AppTheme.TitleFont;
        titleLabel.ForeColor = AppTheme.Text;
        titleLabel.Location = new Point(0, 4);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Image Classifier";
        //
        // subtitleLabel
        //
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = AppTheme.SubtitleFont;
        subtitleLabel.ForeColor = AppTheme.TextMuted;
        subtitleLabel.Location = new Point(2, 38);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Text = "Taş · Kağıt · Makas  —  ML.NET · MobileNetV2";
        //
        // btnOpenImage
        //
        btnOpenImage.Accent = AppTheme.Purple;
        btnOpenImage.AccentEnd = AppTheme.PurpleDeep;
        btnOpenImage.Location = new Point(360, 12);
        btnOpenImage.Name = "btnOpenImage";
        btnOpenImage.Size = new Size(150, 40);
        btnOpenImage.TabIndex = 0;
        btnOpenImage.Text = "Resim Aç";
        btnOpenImage.Click += btnOpenImage_Click;
        //
        // btnScanFolder
        //
        btnScanFolder.Accent = AppTheme.Magenta;
        btnScanFolder.AccentEnd = AppTheme.Orange;
        btnScanFolder.Location = new Point(524, 12);
        btnScanFolder.Name = "btnScanFolder";
        btnScanFolder.Size = new Size(170, 40);
        btnScanFolder.TabIndex = 1;
        btnScanFolder.Text = "Klasör Tara";
        btnScanFolder.Click += btnScanFolder_Click;
        //
        // statusBadge
        //
        statusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusBadge.Location = new Point(962, 15);
        statusBadge.Name = "statusBadge";
        statusBadge.Size = new Size(290, 34);
        statusBadge.TabStop = false;
        statusBadge.Text = "Model yükleniyor…";
        //
        // middleLayout
        //
        middleLayout.ColumnCount = 2;
        middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        middleLayout.Controls.Add(imageCard, 0, 0);
        middleLayout.Controls.Add(resultCard, 1, 0);
        middleLayout.Dock = DockStyle.Fill;
        middleLayout.Margin = new Padding(0, 6, 0, 7);
        middleLayout.Name = "middleLayout";
        middleLayout.RowCount = 1;
        middleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        middleLayout.TabIndex = 1;
        //
        // imageCard: başlık, resim ve resim bilgisi
        //
        imageCard.Controls.Add(pictureBox);
        imageCard.Controls.Add(imageInfoLabel);
        imageCard.Controls.Add(imageTitleLabel);
        imageCard.Dock = DockStyle.Fill;
        imageCard.Margin = new Padding(0, 0, 7, 0);
        imageCard.Name = "imageCard";
        //
        // pictureBox
        //
        pictureBox.BackColor = AppTheme.ImageBackground;
        pictureBox.Dock = DockStyle.Fill;
        pictureBox.Name = "pictureBox";
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox.TabStop = false;
        pictureBox.Paint += pictureBox_Paint;
        //
        // imageInfoLabel
        //
        imageInfoLabel.AutoEllipsis = true;
        imageInfoLabel.Dock = DockStyle.Bottom;
        imageInfoLabel.Font = AppTheme.SmallFont;
        imageInfoLabel.ForeColor = AppTheme.TextMuted;
        imageInfoLabel.Name = "imageInfoLabel";
        imageInfoLabel.Size = new Size(100, 28);
        imageInfoLabel.Text = "Henüz resim seçilmedi";
        imageInfoLabel.TextAlign = ContentAlignment.BottomLeft;
        imageInfoLabel.UseMnemonic = false;
        //
        // imageTitleLabel
        //
        imageTitleLabel.Dock = DockStyle.Top;
        imageTitleLabel.Font = AppTheme.CardTitleFont;
        imageTitleLabel.ForeColor = AppTheme.Text;
        imageTitleLabel.Name = "imageTitleLabel";
        imageTitleLabel.Size = new Size(100, 34);
        imageTitleLabel.Text = "Resim";
        imageTitleLabel.TextAlign = ContentAlignment.TopLeft;
        //
        // resultCard
        //
        resultCard.Controls.Add(resultView);
        resultCard.Controls.Add(resultTitleLabel);
        resultCard.Dock = DockStyle.Fill;
        resultCard.Margin = new Padding(7, 0, 0, 0);
        resultCard.Name = "resultCard";
        //
        // resultView
        //
        resultView.Dock = DockStyle.Fill;
        resultView.Name = "resultView";
        //
        // resultTitleLabel
        //
        resultTitleLabel.Dock = DockStyle.Top;
        resultTitleLabel.Font = AppTheme.CardTitleFont;
        resultTitleLabel.ForeColor = AppTheme.Text;
        resultTitleLabel.Name = "resultTitleLabel";
        resultTitleLabel.Size = new Size(100, 34);
        resultTitleLabel.Text = "Sonuç";
        //
        // bottomLayout
        //
        bottomLayout.ColumnCount = 2;
        bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        bottomLayout.Controls.Add(historyCard, 0, 0);
        bottomLayout.Controls.Add(scanCard, 1, 0);
        bottomLayout.Dock = DockStyle.Fill;
        bottomLayout.Margin = new Padding(0);
        bottomLayout.Name = "bottomLayout";
        bottomLayout.RowCount = 1;
        bottomLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bottomLayout.TabIndex = 2;
        //
        // historyCard: başlık + kaydet butonu, geçmiş listesi
        //
        historyCard.Controls.Add(historyList);
        historyCard.Controls.Add(historyHeader);
        historyCard.Dock = DockStyle.Fill;
        historyCard.Margin = new Padding(0, 0, 7, 0);
        historyCard.Name = "historyCard";
        //
        // historyList
        //
        historyList.Columns.AddRange(new ColumnHeader[] { colHistoryTime, colHistoryFile, colHistoryLabel, colHistoryConfidence });
        historyList.Dock = DockStyle.Fill;
        historyList.Name = "historyList";
        historyList.TabIndex = 3;
        historyList.SelectedIndexChanged += historyList_SelectedIndexChanged;
        colHistoryTime.Text = "Saat";
        colHistoryTime.Width = 80;
        colHistoryFile.Text = "Dosya";
        colHistoryFile.Width = 230;
        colHistoryLabel.Text = "Tahmin";
        colHistoryLabel.Width = 120;
        colHistoryConfidence.Text = "Güven";
        colHistoryConfidence.TextAlign = HorizontalAlignment.Right;
        colHistoryConfidence.Width = 100;
        //
        // historyHeader
        //
        historyHeader.Controls.Add(historyTitleLabel);
        historyHeader.Controls.Add(historyCountLabel);
        historyHeader.Controls.Add(btnSaveHistory);
        historyHeader.Dock = DockStyle.Top;
        historyHeader.Name = "historyHeader";
        historyHeader.Size = new Size(587, 46);
        //
        // historyTitleLabel
        //
        historyTitleLabel.AutoSize = true;
        historyTitleLabel.Font = AppTheme.CardTitleFont;
        historyTitleLabel.ForeColor = AppTheme.Text;
        historyTitleLabel.Location = new Point(0, 6);
        historyTitleLabel.Name = "historyTitleLabel";
        historyTitleLabel.Text = "Tahmin Geçmişi";
        //
        // historyCountLabel
        //
        historyCountLabel.AutoSize = true;
        historyCountLabel.Font = AppTheme.SmallFont;
        historyCountLabel.ForeColor = AppTheme.TextMuted;
        historyCountLabel.Location = new Point(150, 10);
        historyCountLabel.Name = "historyCountLabel";
        historyCountLabel.Text = "0 kayıt";
        //
        // btnSaveHistory
        //
        btnSaveHistory.Accent = AppTheme.PurpleDeep;
        btnSaveHistory.AccentEnd = AppTheme.Purple;
        btnSaveHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSaveHistory.Location = new Point(437, 2);
        btnSaveHistory.Name = "btnSaveHistory";
        btnSaveHistory.Size = new Size(150, 34);
        btnSaveHistory.TabIndex = 2;
        btnSaveHistory.Text = "Geçmişi Kaydet";
        btnSaveHistory.Click += btnSaveHistory_Click;
        //
        // scanCard: başlık + özet, ilerleme çubuğu, sonuç listesi
        //
        scanCard.Controls.Add(scanList);
        scanCard.Controls.Add(scanProgressPanel);
        scanCard.Controls.Add(scanHeader);
        scanCard.Dock = DockStyle.Fill;
        scanCard.Margin = new Padding(7, 0, 0, 0);
        scanCard.Name = "scanCard";
        //
        // scanList
        //
        scanList.Columns.AddRange(new ColumnHeader[] { colScanFile, colScanLabel, colScanConfidence });
        scanList.Dock = DockStyle.Fill;
        scanList.Name = "scanList";
        scanList.TabIndex = 4;
        scanList.SelectedIndexChanged += scanList_SelectedIndexChanged;
        colScanFile.Text = "Dosya";
        colScanFile.Width = 250;
        colScanLabel.Text = "Tahmin";
        colScanLabel.Width = 150;
        colScanConfidence.Text = "Güven";
        colScanConfidence.TextAlign = HorizontalAlignment.Right;
        colScanConfidence.Width = 100;
        //
        // scanProgressPanel
        //
        scanProgressPanel.Controls.Add(scanProgressBar);
        scanProgressPanel.Controls.Add(scanProgressLabel);
        scanProgressPanel.Dock = DockStyle.Top;
        scanProgressPanel.Name = "scanProgressPanel";
        scanProgressPanel.Size = new Size(587, 32);
        //
        // scanProgressBar
        //
        scanProgressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        scanProgressBar.Location = new Point(0, 7);
        scanProgressBar.Name = "scanProgressBar";
        scanProgressBar.Size = new Size(487, 12);
        //
        // scanProgressLabel
        //
        scanProgressLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        scanProgressLabel.Font = AppTheme.SmallFont;
        scanProgressLabel.ForeColor = AppTheme.TextMuted;
        scanProgressLabel.Location = new Point(497, 0);
        scanProgressLabel.Name = "scanProgressLabel";
        scanProgressLabel.Size = new Size(90, 24);
        scanProgressLabel.Text = "0 / 0";
        scanProgressLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // scanHeader
        //
        scanHeader.Controls.Add(scanTitleLabel);
        scanHeader.Controls.Add(scanSummaryLabel);
        scanHeader.Dock = DockStyle.Top;
        scanHeader.Name = "scanHeader";
        scanHeader.Size = new Size(587, 40);
        //
        // scanTitleLabel
        //
        scanTitleLabel.AutoSize = true;
        scanTitleLabel.Font = AppTheme.CardTitleFont;
        scanTitleLabel.ForeColor = AppTheme.Text;
        scanTitleLabel.Location = new Point(0, 6);
        scanTitleLabel.Name = "scanTitleLabel";
        scanTitleLabel.Text = "Klasör Taraması";
        //
        // scanSummaryLabel
        //
        scanSummaryLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        scanSummaryLabel.AutoEllipsis = true;
        scanSummaryLabel.Font = AppTheme.SmallFont;
        scanSummaryLabel.ForeColor = AppTheme.TextMuted;
        scanSummaryLabel.Location = new Point(160, 8);
        scanSummaryLabel.Name = "scanSummaryLabel";
        scanSummaryLabel.Size = new Size(427, 22);
        scanSummaryLabel.Text = "Henüz klasör taranmadı";
        scanSummaryLabel.TextAlign = ContentAlignment.MiddleRight;
        scanSummaryLabel.UseMnemonic = false;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppTheme.Background;
        ClientSize = new Size(1280, 860);
        Controls.Add(rootLayout);
        Font = AppTheme.NormalFont;
        ForeColor = AppTheme.Text;
        MinimumSize = new Size(1100, 760);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Image Classifier – Taş · Kağıt · Makas";
        rootLayout.ResumeLayout(false);
        topBar.ResumeLayout(false);
        topBar.PerformLayout();
        middleLayout.ResumeLayout(false);
        imageCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
        resultCard.ResumeLayout(false);
        bottomLayout.ResumeLayout(false);
        historyCard.ResumeLayout(false);
        historyHeader.ResumeLayout(false);
        historyHeader.PerformLayout();
        scanCard.ResumeLayout(false);
        scanProgressPanel.ResumeLayout(false);
        scanHeader.ResumeLayout(false);
        scanHeader.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel rootLayout;
    private Panel topBar;
    private Label titleLabel;
    private Label subtitleLabel;
    private AccentButton btnOpenImage;
    private AccentButton btnScanFolder;
    private StatusBadge statusBadge;
    private TableLayoutPanel middleLayout;
    private CardPanel imageCard;
    private PictureBox pictureBox;
    private Label imageInfoLabel;
    private Label imageTitleLabel;
    private CardPanel resultCard;
    private ResultView resultView;
    private Label resultTitleLabel;
    private TableLayoutPanel bottomLayout;
    private CardPanel historyCard;
    private DarkListView historyList;
    private ColumnHeader colHistoryTime;
    private ColumnHeader colHistoryFile;
    private ColumnHeader colHistoryLabel;
    private ColumnHeader colHistoryConfidence;
    private Panel historyHeader;
    private Label historyTitleLabel;
    private Label historyCountLabel;
    private AccentButton btnSaveHistory;
    private CardPanel scanCard;
    private DarkListView scanList;
    private ColumnHeader colScanFile;
    private ColumnHeader colScanLabel;
    private ColumnHeader colScanConfidence;
    private Panel scanProgressPanel;
    private GradientProgressBar scanProgressBar;
    private Label scanProgressLabel;
    private Panel scanHeader;
    private Label scanTitleLabel;
    private Label scanSummaryLabel;
}
