namespace Trainer.Data;

/// <summary>Veri setinin eğitim, doğrulama (erken durdurma için) ve test bölümleri.</summary>
public sealed class DatasetSplit
{
    public DatasetSplit(
        IReadOnlyList<ImageData> train,
        IReadOnlyList<ImageData> validation,
        IReadOnlyList<ImageData> test,
        IReadOnlyList<string> classes)
    {
        Train = train;
        Validation = validation;
        Test = test;
        Classes = classes;
    }

    public IReadOnlyList<ImageData> Train { get; }

    public IReadOnlyList<ImageData> Validation { get; }

    /// <summary>Eğitimde hiç kullanılmayan, yalnızca son değerlendirme için ayrılan resimler.</summary>
    public IReadOnlyList<ImageData> Test { get; }

    /// <summary>Alfabetik sınıf adları (klasör adları).</summary>
    public IReadOnlyList<string> Classes { get; }

    public int Total => Train.Count + Validation.Count + Test.Count;
}
