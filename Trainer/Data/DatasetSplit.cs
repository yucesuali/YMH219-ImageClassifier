namespace Trainer.Data;

/// <summary>Veri setinin eğitim ve test bölümleri.</summary>
public sealed class DatasetSplit
{
    public DatasetSplit(IReadOnlyList<ImageData> train, IReadOnlyList<ImageData> test, IReadOnlyList<string> classes)
    {
        Train = train;
        Test = test;
        Classes = classes;
    }

    public IReadOnlyList<ImageData> Train { get; }

    public IReadOnlyList<ImageData> Test { get; }

    /// <summary>Alfabetik sınıf adları (klasör adları).</summary>
    public IReadOnlyList<string> Classes { get; }

    public int Total => Train.Count + Test.Count;
}
