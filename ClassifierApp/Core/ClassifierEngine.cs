using ClassifierApp.Contracts;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ClassifierApp.Core;

/// <summary>
/// Eğitilmiş ML.NET modelini yükler ve resimler için tahmin yapar.
/// PredictionEngine iş parçacığı güvenli olmadığından tahminler kilitle sıraya alınır.
/// </summary>
public sealed class ClassifierEngine : IDisposable
{
    /// <summary>Uygulama klasörüne göre varsayılan model yolu.</summary>
    public static string DefaultModelPath => Path.Combine(AppContext.BaseDirectory, "MLModel", "rps-model.zip");

    private readonly MLContext _ml = new();
    private readonly object _sync = new();
    private PredictionEngine<ImageInput, ImageOutput>? _engine;
    private IReadOnlyList<ClassLabel> _labels = Array.Empty<ClassLabel>();

    public bool IsLoaded => _engine != null;

    /// <summary>Modeldeki sınıflar (olasılık dizisinin sırasıyla).</summary>
    public IReadOnlyList<ClassLabel> Labels => _labels;

    /// <summary>Modeli dosyadan yükler; yoksa veya bozuksa ClassifierException fırlatır.</summary>
    public void Load(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new ClassifierException("Model bulunamadı",
                "Model dosyası (MLModel/rps-model.zip) bulunamadı.\n\n" +
                "Önce Trainer projesini çalıştırarak modeli eğitin, ardından uygulamayı yeniden derleyin.");

        try
        {
            ITransformer model = _ml.Model.Load(modelPath, out _);
            var engine = _ml.Model.CreatePredictionEngine<ImageInput, ImageOutput>(model);
            IReadOnlyList<ClassLabel> labels = ReadLabels(engine.OutputSchema);

            lock (_sync)
            {
                _engine?.Dispose();
                _engine = engine;
                _labels = labels;
            }
        }
        catch (ClassifierException)
        {
            throw;
        }
        catch (DllNotFoundException ex)
        {
            throw new ClassifierException("TensorFlow yüklenemedi",
                "TensorFlow yerel kütüphanesi yüklenemedi. Uygulama 64 bit Windows ve AVX destekli işlemci gerektirir.", ex);
        }
        catch (Exception ex)
        {
            // Zip bozuk, eksik veya farklı bir modele ait
            throw new ClassifierException("Model yüklenemedi",
                "Model dosyası bozuk ya da bu uygulamayla uyumsuz.\n" +
                "Trainer projesiyle modeli yeniden eğitmeyi deneyin.\n\nAyrıntı: " + ex.Message, ex);
        }
    }

    /// <summary>Tek bir resim için tahmin yapar.</summary>
    public PredictionResult Predict(string imagePath)
    {
        if (_engine == null)
            throw new ClassifierException("Model hazır değil", "Tahmin yapmadan önce modelin yüklenmesi gerekir.");

        ImageFileValidator.Validate(imagePath);

        // TensorFlow yalnızca JPEG/PNG/GIF çözebiliyor; BMP gibi diğer biçimler geçici PNG'ye çevrilir
        string? tempFile = ImageFileValidator.IsModelReadable(imagePath) ? null : ImageFileValidator.ConvertToTempPng(imagePath);

        ImageOutput output;
        try
        {
            lock (_sync)
                output = _engine.Predict(new ImageInput { ImagePath = tempFile ?? imagePath });
        }
        catch (Exception ex)
        {
            throw new ClassifierException("Tahmin yapılamadı",
                $"\"{Path.GetFileName(imagePath)}\" için tahmin yapılamadı. Resim biçimi model tarafından okunamıyor olabilir.\n\nAyrıntı: {ex.Message}", ex);
        }
        finally
        {
            if (tempFile != null)
                TryDelete(tempFile);
        }

        if (output.Score.Length != _labels.Count)
            throw new ClassifierException("Tahmin yapılamadı", "Modelin döndürdüğü olasılık sayısı sınıf sayısıyla uyuşmuyor.");

        // Olasılıkların toplamı 1 olmalı; değilse resim modelde çözülememiştir
        float sum = output.Score.Sum();
        if (float.IsNaN(sum) || sum < 0.9f || sum > 1.1f)
            throw new ClassifierException("Tahmin yapılamadı",
                $"\"{Path.GetFileName(imagePath)}\" model tarafından çözülemedi; geçerli bir olasılık üretilemedi.");

        var scores = _labels.Select((label, i) => new ClassScore(label, output.Score[i])).ToList();
        return new PredictionResult(imagePath, ClassLabel.From(output.PredictedLabel), scores, DateTime.Now);
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _engine?.Dispose();
            _engine = null;
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Geçici dosya silinemezse sistem temizliğine bırakılır
        }
    }

    // Sınıf adları önce Score sütununun slot adlarından, yoksa etiket anahtarlarından okunur
    private static IReadOnlyList<ClassLabel> ReadLabels(DataViewSchema schema)
    {
        VBuffer<ReadOnlyMemory<char>> names = default;
        DataViewSchema.Column? score = schema.GetColumnOrNull("Score");
        if (score?.HasSlotNames() == true)
            score.Value.GetSlotNames(ref names);
        else if (schema.GetColumnOrNull("LabelKey") is { } key && key.HasKeyValues())
            key.GetKeyValues(ref names);

        var labels = names.DenseValues().Select(n => ClassLabel.From(n.ToString())).ToList();
        if (labels.Count < 2)
            throw new ClassifierException("Model yüklenemedi", "Model en az iki sınıf içermiyor; yeniden eğitilmesi gerekir.");
        return labels;
    }
}
