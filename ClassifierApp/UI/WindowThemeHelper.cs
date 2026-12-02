using System.Runtime.InteropServices;

namespace ClassifierApp.UI;

/// <summary>
/// Pencere başlık çubuğunu, kaydırma çubuklarını ve liste başlıklarını koyu temaya uyarlar.
/// Desteklenmeyen Windows sürümlerinde sessizce varsayılan görünüm kalır.
/// </summary>
internal static class WindowThemeHelper
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int LVM_GETHEADER = 0x1000 + 31;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string? subIdList);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

    /// <summary>Başlık çubuğunu koyu yapar (Windows 10 20H1 ve sonrası).</summary>
    public static void ApplyDarkTitleBar(Form form)
    {
        try
        {
            int enabled = 1;
            DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref enabled, sizeof(int));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Eski sistemlerde açık başlık çubuğu kalır
        }
    }

    /// <summary>
    /// ListView'in sütun başlığı şeridini koyu yapar. Listenin kendisine tema verilmez;
    /// Windows 11 koyu liste teması boş alanda sütun ayırıcı çizgileri çiziyor.
    /// </summary>
    public static void ApplyDarkListView(ListView listView)
    {
        try
        {
            SetWindowTheme(listView.Handle, "DarkMode_Explorer", null);
            IntPtr header = SendMessage(listView.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
            if (header != IntPtr.Zero)
                SetWindowTheme(header, "DarkMode_ItemsView", null);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Desteklenmiyorsa varsayılan görünüm kalır
        }
    }
}
