using Microsoft.ML.Data;

namespace ClassifierApp.Contracts;

/// <summary>Modelin çıktısı: tahmin edilen sınıf adı ve her sınıfın olasılığı.</summary>
public class ImageOutput
{
    /// <summary>Tahmin edilen sınıf (klasör adı: rock / paper / scissors).</summary>
    [ColumnName("PredictedLabelValue")]
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Sınıf olasılıkları; sırası modeldeki sınıf sırasıyla aynıdır.</summary>
    public float[] Score { get; set; } = Array.Empty<float>();
}
