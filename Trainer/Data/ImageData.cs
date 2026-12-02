namespace Trainer.Data;

/// <summary>Eğitim/test kümesindeki tek bir resim: dosya yolu ve sınıf etiketi (klasör adı).</summary>
public class ImageData
{
    public string ImagePath { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}
