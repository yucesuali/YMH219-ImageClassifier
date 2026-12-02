namespace ClassifierApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 860);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Image Classifier – Taş · Kağıt · Makas";
        ResumeLayout(false);
    }
}
