namespace Trainer.Data;

/// <summary>
/// dataset/&lt;sınıf&gt;/ klasörlerindeki resimleri okur ve her sınıfı ayrı ayrı
/// (katmanlı) eğitim/doğrulama/test olarak böler. Sabit tohum sayesinde her çalıştırmada
/// aynı bölme oluşur.
/// </summary>
public sealed class DatasetLoader
{
    private static readonly string[] SupportedExtensions = { ".png", ".jpg", ".jpeg" };

    private readonly string _datasetFolder;
    private readonly double _testFraction;
    private readonly double _validationFraction;
    private readonly int _seed;

    public DatasetLoader(string datasetFolder, double testFraction = 0.2, double validationFraction = 0.1, int seed = 1)
    {
        if (testFraction <= 0 || validationFraction <= 0 || testFraction + validationFraction >= 0.9)
            throw new ArgumentOutOfRangeException(nameof(testFraction), "Test ve doğrulama oranları geçersiz.");

        _datasetFolder = datasetFolder;
        _testFraction = testFraction;
        _validationFraction = validationFraction;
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
        var validation = new List<ImageData>();
        var test = new List<ImageData>();

        foreach (var (name, files) in classFolders)
        {
            if (files.Count < 5)
                throw new TrainerException($"'{name}' sınıfında çok az resim var ({files.Count}); en az 5 gerekir.");

            // Sınıf içinde karıştır: önce test, sonra doğrulama payı ayrılır, kalanı eğitim
            var shuffled = files.OrderBy(_ => random.Next()).ToList();
            int testCount = Math.Max(1, (int)Math.Round(files.Count * _testFraction));
            int validationCount = Math.Max(1, (int)Math.Round(files.Count * _validationFraction));

            test.AddRange(ToData(shuffled.Take(testCount), name));
            validation.AddRange(ToData(shuffled.Skip(testCount).Take(validationCount), name));
            train.AddRange(ToData(shuffled.Skip(testCount + validationCount), name));
        }

        // Eğitim kümesi sınıflar karışık gelsin diye tekrar karıştırılır
        train = train.OrderBy(_ => random.Next()).ToList();

        return new DatasetSplit(train, validation, test, classFolders.Select(c => c.Name).ToList());
    }

    private static IEnumerable<ImageData> ToData(IEnumerable<string> files, string label) =>
        files.Select(f => new ImageData { ImagePath = f, Label = label });

    private static List<string> GetImages(string folder) =>
        Directory.EnumerateFiles(folder)
            .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .OrderBy(f => f, StringComparer.Ordinal)
            .ToList();
}
