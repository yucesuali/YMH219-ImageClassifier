namespace ClassifierApp;

internal static class Program
{
    /// <summary>Uygulamanın giriş noktası.</summary>
    [STAThread]
    private static void Main()
    {
        // Beklenmeyen hatalar uygulamayı kapatmak yerine mesajla bildirilir
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpected(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ShowUnexpected(ex);
        };

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static void ShowUnexpected(Exception ex) =>
        MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}\n\nİşleme devam edebilirsiniz.",
            "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
