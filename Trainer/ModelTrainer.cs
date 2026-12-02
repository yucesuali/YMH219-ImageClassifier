using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms;
using Microsoft.ML.Vision;
using Trainer.Data;

namespace Trainer;

/// <summary>Eğitim sonucu: model, test metrikleri ve sınıf sırası.</summary>
public sealed record TrainingResult(
    ITransformer Model,
    DataViewSchema InputSchema,
    MulticlassClassificationMetrics Metrics,
    IReadOnlyList<string> Labels);

/// <summary>
/// MobileNetV2 ile transfer öğrenme yapan ML.NET işlem hattını kurar, eğitir,
/// test kümesinde değerlendirir ve modeli .zip olarak kaydeder.
/// </summary>
public sealed class ModelTrainer
{
    // Uygulamanın da kullandığı sütun adları
    public const string LabelKeyColumn = "LabelKey";
    public const string ImageBytesColumn = "Image";
    public const string PredictedLabelValueColumn = "PredictedLabelValue";

    private readonly MLContext _ml = new(seed: 1);
    private readonly string _workspace;

    public ModelTrainer(string workspace)
    {
        _workspace = workspace;
    }

    public TrainingResult Train(DatasetSplit split)
    {
        PrepareWorkspace();

        IDataView trainData = _ml.Data.LoadFromEnumerable(split.Train);
        IDataView validationData = _ml.Data.LoadFromEnumerable(split.Validation);
        IDataView testData = _ml.Data.LoadFromEnumerable(split.Test);

        // Ön işleme: etiket → anahtar (alfabetik), dosya yolu → ham resim baytları
        var preprocessing = _ml.Transforms.Conversion.MapValueToKey(
                outputColumnName: LabelKeyColumn,
                inputColumnName: nameof(ImageData.Label),
                keyOrdinality: ValueToKeyMappingEstimator.KeyOrdinality.ByValue)
            .Append(_ml.Transforms.LoadRawImageBytes(
                outputColumnName: ImageBytesColumn,
                imageFolder: null,
                inputColumnName: nameof(ImageData.ImagePath)));

        var options = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = ImageBytesColumn,
            LabelColumnName = LabelKeyColumn,
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            Epoch = 60,
            BatchSize = 10,
            LearningRate = 0.01f,
            WorkspacePath = _workspace,
            // Erken durdurma doğrulama kümesine bakar
            ValidationSet = preprocessing.Fit(trainData).Transform(validationData),
            // Ara metrikleri kısa satırlarla yaz
            MetricsCallback = PrintProgress,
        };

        // Ön işleme → sınıflandırıcı → tahmin anahtarı metne
        var pipeline = preprocessing
            .Append(_ml.MulticlassClassification.Trainers.ImageClassification(options))
            .Append(_ml.Transforms.Conversion.MapKeyToValue(
                outputColumnName: PredictedLabelValueColumn,
                inputColumnName: "PredictedLabel"));

        ITransformer model = pipeline.Fit(trainData);

        // Test kümesinde değerlendirme
        IDataView predictions = model.Transform(testData);
        MulticlassClassificationMetrics metrics = _ml.MulticlassClassification.Evaluate(
            predictions, labelColumnName: LabelKeyColumn, scoreColumnName: "Score", predictedLabelColumnName: "PredictedLabel");

        return new TrainingResult(model, trainData.Schema, metrics, ReadLabels(predictions));
    }

    public void Save(TrainingResult result, string modelFile)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(modelFile)!);
        _ml.Model.Save(result.Model, result.InputSchema, modelFile);
    }

    // Çalışma klasörü her eğitimde silinip yeniden oluşturulur (eski önbellek karışmasın)
    private void PrepareWorkspace()
    {
        try
        {
            if (Directory.Exists(_workspace))
                Directory.Delete(_workspace, recursive: true);
            Directory.CreateDirectory(_workspace);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new TrainerException("Çalışma klasörü temizlenemedi; açık bir dosya olabilir.", ex);
        }
    }

    // Anahtar sütunundaki sınıf adları (karışıklık matrisinin satır/sütun sırası)
    private static IReadOnlyList<string> ReadLabels(IDataView data)
    {
        VBuffer<ReadOnlyMemory<char>> keys = default;
        data.Schema[LabelKeyColumn].GetKeyValues(ref keys);
        return keys.DenseValues().Select(k => k.ToString()).ToList();
    }

    private static void PrintProgress(ImageClassificationTrainer.ImageClassificationMetrics metric)
    {
        if (metric.Bottleneck != null)
        {
            // Darboğaz (öznitelik) hesaplaması: her 50 resimde bir satır
            if (metric.Bottleneck.Index % 50 == 0)
                Console.WriteLine($"  Öznitelik çıkarma [{metric.Bottleneck.DatasetUsed}] resim {metric.Bottleneck.Index}");
        }
        else if (metric.Train != null)
        {
            var t = metric.Train;
            if (t.DatasetUsed == ImageClassificationTrainer.ImageClassificationMetrics.Dataset.Train && t.Epoch % 10 == 0)
                Console.WriteLine($"  Tur {t.Epoch,3}: eğitim doğruluğu {t.Accuracy:P1}, kayıp {t.CrossEntropy:F3}");
            else if (t.DatasetUsed == ImageClassificationTrainer.ImageClassificationMetrics.Dataset.Validation && t.Epoch % 10 == 0)
                Console.WriteLine($"           doğrulama doğruluğu {t.Accuracy:P1}");
        }
    }
}
