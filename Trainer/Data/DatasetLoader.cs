namespace Trainer.Data;

/// <summary>
/// dataset/&lt;sınıf&gt;/ klasörlerindeki resimleri okur ve her sınıfı ayrı ayrı
/// (katmanlı) eğitim/test olarak böler. Sabit tohum sayesinde her çalıştırmada
/// aynı bölme oluşur.
/// </summary>
public sealed class DatasetLoader
{
    private static readonly string[] SupportedExtensions = { ".png", ".jpg", ".jpeg" };

    private readonly string _datasetFolder;
    private readonly double _testFraction;
    private readonly int _seed;

    public DatasetLoader(string datasetFolder, double testFraction = 0.2, int seed = 1)
    {
        if (testFraction <= 0 || testFraction >= 1)
            throw new ArgumentOutOfRangeException(nameof(testFraction), "Test oranı 0 ile 1 arasında olmalı.");

        _datasetFolder = datasetFolder;
        _testFraction = testFraction;
        _seed = seed;
    }

    public DatasetSplit Load()
    {
        if (!Directory.Exists(_datasetFolder))
            throw new TrainerException(
                "Veri seti bulunamadı. Önce repo kökünde şu komutu çalıştırın:\n" +
                "  powershell -ExecutionPolicy Bypass -File tools/veri-indir.ps1");

        // Her alt klasör bir sınıftır; resmi olmayan klasörler atlanır
        var classFolders = Directory.GetDirectories(_datasetFolder)
            .Select(dir => (Name: Path.GetFileName(dir), Files: GetImages(dir)))
            .Where(c => c.Files.Count > 0)
            .OrderBy(c => c.Name, StringComparer.Ordinal)
            .ToList();

        if (classFolders.Count < 2)
            throw new TrainerException("Eğitim için en az iki sınıf klasörü (içinde resim olan) gerekir.");

        var random = new Random(_seed);
        var train = new List<ImageData>();
        var test = new List<ImageData>();

        foreach (var (name, files) in classFolders)
        {
            if (files.Count < 5)
                throw new TrainerException($"'{name}' sınıfında çok az resim var ({files.Count}); en az 5 gerekir.");

            // Sınıf içinde karıştır, ilk kısmı teste ayır
            var shuffled = files.OrderBy(_ => random.Next()).ToList();
            int testCount = Math.Max(1, (int)Math.Round(files.Count * _testFraction));

            test.AddRange(shuffled.Take(testCount).Select(f => new ImageData { ImagePath = f, Label = name }));
            train.AddRange(shuffled.Skip(testCount).Select(f => new ImageData { ImagePath = f, Label = name }));
        }

        // Eğitim kümesi sınıflar karışık gelsin diye tekrar karıştırılır
        train = train.OrderBy(_ => random.Next()).ToList();

        return new DatasetSplit(train, test, classFolders.Select(c => c.Name).ToList());
    }

    private static List<string> GetImages(string folder) =>
        Directory.EnumerateFiles(folder)
            .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .OrderBy(f => f, StringComparer.Ordinal)
            .ToList();
}
