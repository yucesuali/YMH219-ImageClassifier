namespace ClassifierApp.Contracts;

/// <summary>
/// Modelin giriş satırı. Sütun adları Trainer'daki eğitim verisiyle aynı olmalıdır.
/// Tahminde etiket bilinmediği için Label boş bırakılır.
/// </summary>
public class ImageInput
{
    public string ImagePath { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}
