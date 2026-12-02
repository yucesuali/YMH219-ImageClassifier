using System.Drawing;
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
