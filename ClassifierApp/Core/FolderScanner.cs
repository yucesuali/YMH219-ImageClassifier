namespace ClassifierApp.Core;

/// <summary>Klasör taramasında tek bir dosyanın sonucu: tahmin ya da hata mesajı.</summary>
public sealed class ScanItem
{
    private ScanItem(string filePath, PredictionResult? result, string? error)
    {
        FilePath = filePath;
        Result = result;
        Error = error;
    }

    public string FilePath { get; }

    public string FileName => Path.GetFileName(FilePath);

    public PredictionResult? Result { get; }

    public string? Error { get; }

    public bool Succeeded => Result != null;

    public static ScanItem Success(PredictionResult result) => new(result.FilePath, result, null);

    public static ScanItem Failure(string filePath, string error) => new(filePath, null, error);
}

/// <summary>Tarama ilerlemesi: kaç dosya bitti, toplam kaç dosya ve son işlenen dosya.</summary>
public sealed record ScanProgress(int Done, int Total, ScanItem Item);

/// <summary>Tarama özeti: tüm sonuçlar ve sınıf bazlı sayılar.</summary>
public sealed class ScanSummary
{
    public ScanSummary(IReadOnlyList<ScanItem> items, int total, bool cancelled)
    {
        Items = items;
        Total = total;
        Cancelled = cancelled;
    }

    public IReadOnlyList<ScanItem> Items { get; }

    /// <summary>Klasördeki resim sayısı (iptal edilirse Items daha az olabilir).</summary>
    public int Total { get; }

    public bool Cancelled { get; }

    public int Failed => Items.Count(i => !i.Succeeded);

    /// <summary>Her sınıfa düşen tahmin sayısı.</summary>
    public IEnumerable<(ClassLabel Label, int Count)> CountsByClass(IEnumerable<ClassLabel> labels) =>
        labels.Select(l => (l, Items.Count(i => i.Result?.Predicted.Key == l.Key)));
}

/// <summary>
/// Bir klasördeki tüm resimleri arka planda sırayla tahmin eder.
/// Okunamayan dosyalar taramayı durdurmaz; listede hata olarak gösterilir.
/// </summary>
public sealed class FolderScanner
{
    private readonly ClassifierEngine _engine;

    public FolderScanner(ClassifierEngine engine)
    {
        _engine = engine;
    }

    /// <summary>Klasördeki (alt klasörler hariç) desteklenen resimleri ada göre sıralı verir.</summary>
    public static IReadOnlyList<string> FindImages(string folder)
    {
        if (!Directory.Exists(folder))
            throw new ClassifierException("Klasör bulunamadı", "Seçilen klasör bulunamadı.");

        List<string> files;
        try
        {
            files = Directory.EnumerateFiles(folder)
                .Where(ImageFileValidator.HasSupportedExtension)
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException("Klasör okunamadı", $"Klasör okunamadı: {ex.Message}", ex);
        }

        if (files.Count == 0)
            throw new ClassifierException("Klasör boş",
                $"\"{Path.GetFileName(folder.TrimEnd(Path.DirectorySeparatorChar))}\" klasöründe taranacak resim yok.\n" +
                "Desteklenen türler: JPG, PNG, BMP, GIF (alt klasörler taranmaz).");
        return files;
    }

    /// <summary>Klasörü tarar; her dosyadan sonra ilerleme bildirir, iptal edilebilir.</summary>
    public Task<ScanSummary> ScanAsync(string folder, IProgress<ScanProgress>? progress, CancellationToken token)
    {
        IReadOnlyList<string> files = FindImages(folder);

        return Task.Run(() =>
        {
            var items = new List<ScanItem>(files.Count);
            foreach (string file in files)
            {
                if (token.IsCancellationRequested)
                    break;

                ScanItem item;
                try
                {
                    item = ScanItem.Success(_engine.Predict(file));
                }
                catch (ClassifierException ex)
                {
                    item = ScanItem.Failure(file, ex.Title);
                }

                items.Add(item);
                progress?.Report(new ScanProgress(items.Count, files.Count, item));
            }

            return new ScanSummary(items, files.Count, token.IsCancellationRequested);
        });
    }
}
