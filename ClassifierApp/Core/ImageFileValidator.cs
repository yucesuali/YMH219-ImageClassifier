using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClassifierApp.Core;

/// <summary>
/// Resim dosyasının var olduğunu, desteklenen türde olduğunu ve gerçekten açılabildiğini denetler.
/// Bozuk dosyalar modele gönderilmeden önce yakalanır.
/// </summary>
public static class ImageFileValidator
{
    public static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

    /// <summary>Dosya açma penceresi için filtre metni.</summary>
    public static string DialogFilter =>
        "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar (*.*)|*.*";

    public static bool HasSupportedExtension(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant());

    /// <summary>Dosyayı denetler; sorun varsa ClassifierException fırlatır.</summary>
    public static void Validate(string path)
    {
        if (!File.Exists(path))
            throw new ClassifierException("Resim bulunamadı",
                $"\"{Path.GetFileName(path)}\" dosyası bulunamadı. Taşınmış veya silinmiş olabilir.");

        if (!HasSupportedExtension(path))
            throw new ClassifierException("Desteklenmeyen dosya",
                $"\"{Path.GetFileName(path)}\" bir resim dosyası değil.\nDesteklenen türler: JPG, PNG, BMP, GIF.");

        // Başlık bilgisini okuyarak resmin gerçekten çözülebildiğini kontrol et
        using Image image = Load(path);
        if (image.Width < 1 || image.Height < 1)
            throw new ClassifierException("Geçersiz resim", $"\"{Path.GetFileName(path)}\" boş bir resim.");
    }

    /// <summary>
    /// Dosyanın ilk baytlarına (imzasına) bakarak TensorFlow'un doğrudan çözebileceği
    /// bir biçim (JPEG, PNG, GIF) olup olmadığını söyler. Uzantıya güvenilmez.
    /// </summary>
    public static bool IsModelReadable(string path)
    {
        var header = new byte[4];
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            if (stream.Read(header, 0, header.Length) < header.Length)
                return false;
        }

        bool jpeg = header[0] == 0xFF && header[1] == 0xD8;
        bool png = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        bool gif = header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46;
        return jpeg || png || gif;
    }

    /// <summary>Resmi geçici klasöre PNG olarak yazar ve yolunu döndürür (silmek çağırana aittir).</summary>
    public static string ConvertToTempPng(string path)
    {
        string temp = Path.Combine(Path.GetTempPath(), $"rps-{Guid.NewGuid():N}.png");
        using Image image = Load(path);
        try
        {
            image.Save(temp, ImageFormat.Png);
        }
        catch (Exception ex) when (ex is ExternalException or IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException("Resim dönüştürülemedi",
                $"\"{Path.GetFileName(path)}\" model için PNG'ye dönüştürülemedi: {ex.Message}", ex);
        }
        return temp;
    }

    /// <summary>
    /// Resmi dosyayı kilitlemeden belleğe yükler (PictureBox'ta gösterim için).
    /// Çağıran, dönen resmi Dispose etmelidir.
    /// </summary>
    public static Image Load(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using Image original = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
            return new Bitmap(original);
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or ExternalException)
        {
            // GDI+ bozuk resimlerde ArgumentException veya OutOfMemoryException verir
            throw new ClassifierException("Geçersiz resim",
                $"\"{Path.GetFileName(path)}\" açılamadı. Dosya bozuk ya da resim biçimi tanınmıyor.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException("Resim okunamadı",
                $"\"{Path.GetFileName(path)}\" okunamadı: {ex.Message}", ex);
        }
    }
}
