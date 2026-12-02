using System.Text;

namespace ClassifierApp.Core;

/// <summary>Yapılan tahminleri bellekte tutar ve istenince düz metin (.txt) dosyasına yazar.</summary>
public sealed class HistoryLogger
{
    private readonly List<PredictionResult> _entries = new();

    public IReadOnlyList<PredictionResult> Entries => _entries;

    public int Count => _entries.Count;

    public void Add(PredictionResult result) => _entries.Add(result);

    /// <summary>Kaydetme penceresinde önerilecek dosya adı.</summary>
    public static string SuggestFileName() => $"tahmin-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.txt";

    /// <summary>Geçmişi UTF-8 metin dosyasına yazar; her satırda tüm sınıf olasılıkları da bulunur.</summary>
    public void Save(string path)
    {
        if (_entries.Count == 0)
            throw new ClassifierException("Geçmiş boş", "Kaydedilecek tahmin yok. Önce bir resim ya da klasör tahmin edin.");

        try
        {
            File.WriteAllText(path, BuildText(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException("Geçmiş kaydedilemedi",
                $"Dosya yazılamadı: {ex.Message}\nFarklı bir klasör seçmeyi deneyin.", ex);
        }
    }

    private string BuildText()
    {
        // Sütun başlıkları ilk kaydın sınıf sırasıyla oluşturulur
        IReadOnlyList<ClassLabel> labels = _entries[0].Scores.Select(s => s.Label).ToList();
        int nameWidth = Math.Max(5, _entries.Max(e => e.FileName.Length));

        var sb = new StringBuilder();
        sb.AppendLine("Taş-Kağıt-Makas Görüntü Sınıflandırma – Tahmin Geçmişi");
        sb.AppendLine($"Kayıt zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine($"Tahmin sayısı: {_entries.Count}");
        sb.AppendLine();

        string header = $"{"Saat",-8} | {"Dosya".PadRight(nameWidth)} | {"Tahmin",-7} | {"Güven",7}";
        foreach (ClassLabel label in labels)
            header += $" | {label.Name,7}";
        sb.AppendLine(header);
        sb.AppendLine(new string('-', header.Length));

        foreach (PredictionResult e in _entries)
        {
            string line = $"{e.Time:HH:mm:ss} | {e.FileName.PadRight(nameWidth)} | {e.Predicted.Name,-7} | {e.Confidence,7:P1}";
            foreach (ClassLabel label in labels)
            {
                float p = e.Scores.FirstOrDefault(s => s.Label.Key == label.Key)?.Probability ?? 0f;
                line += $" | {p,7:P1}";
            }
            sb.AppendLine(line);
        }

        return sb.ToString();
    }
}
