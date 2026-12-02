namespace ClassifierApp.Core;

/// <summary>Tek bir sınıfın olasılığı.</summary>
public sealed record ClassScore(ClassLabel Label, float Probability);

/// <summary>Bir resim için tahmin sonucu: en olası sınıf, güven ve tüm sınıf olasılıkları.</summary>
public sealed class PredictionResult
{
    public PredictionResult(string filePath, ClassLabel predicted, IReadOnlyList<ClassScore> scores, DateTime time)
    {
        FilePath = filePath;
        Predicted = predicted;
        Scores = scores;
        Time = time;
    }

    public string FilePath { get; }

    public string FileName => Path.GetFileName(FilePath);

    public ClassLabel Predicted { get; }

    /// <summary>Olasılığı yüksekten düşüğe sıralı değil, modeldeki sınıf sırasıyla.</summary>
    public IReadOnlyList<ClassScore> Scores { get; }

    public DateTime Time { get; }

    /// <summary>Tahmin edilen sınıfın olasılığı (0–1).</summary>
    public float Confidence =>
        Scores.FirstOrDefault(s => s.Label.Key == Predicted.Key)?.Probability ?? 0f;
}
