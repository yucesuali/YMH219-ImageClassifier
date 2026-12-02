namespace Trainer;

/// <summary>
/// Repo kökünü bulur ve eğitimde kullanılan klasörleri verir.
/// Kök, ImageClassifier.sln dosyasını içeren klasördür; böylece Trainer
/// hem "dotnet run" ile hem de bin klasöründen çalıştırıldığında aynı yerleri kullanır.
/// </summary>
public sealed class TrainerPaths
{
    private const string SolutionFile = "ImageClassifier.sln";

    private TrainerPaths(string root)
    {
        Root = root;
    }

    public string Root { get; }

    /// <summary>tools/veri-indir.ps1 ile indirilen resimler (repoya girmez).</summary>
    public string Dataset => Path.Combine(Root, "dataset");

    /// <summary>ML.NET'in ara dosyaları (her eğitimde temizlenir, repoya girmez).</summary>
    public string Workspace => Path.Combine(Root, "workspace");

    /// <summary>Eğitilen modelin kaydedildiği dosya.</summary>
    public string ModelFile => Path.Combine(Root, "MLModel", "rps-model.zip");

    /// <summary>Önce çalışma klasöründen, sonra program klasöründen yukarı doğru repo kökünü arar.</summary>
    public static TrainerPaths Locate()
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            DirectoryInfo? dir = new(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, SolutionFile)))
                    return new TrainerPaths(dir.FullName);
                dir = dir.Parent;
            }
        }

        throw new TrainerException(
            $"Repo kökü bulunamadı ({SolutionFile} yok). Trainer'ı repo klasörü içinden çalıştırın.");
    }

    /// <summary>Repo kökü yerine göreli yol (ekrana yazarken tam yol göstermemek için).</summary>
    public string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');
}
