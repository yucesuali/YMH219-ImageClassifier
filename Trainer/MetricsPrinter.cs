using Microsoft.ML.Data;

namespace Trainer;

/// <summary>Test metriklerini, sınıf bazlı skorları ve karışıklık matrisini konsola yazar.</summary>
public static class MetricsPrinter
{
    // Klasör adlarının Türkçe karşılıkları (yalnızca ekranda gösterim için)
    private static readonly Dictionary<string, string> TurkishNames = new()
    {
        ["rock"] = "Taş",
        ["paper"] = "Kağıt",
        ["scissors"] = "Makas",
    };

    public static void Print(MulticlassClassificationMetrics metrics, IReadOnlyList<string> labels)
    {
        ConfusionMatrix cm = metrics.ConfusionMatrix;
        int n = labels.Count;

        Console.WriteLine();
        Console.WriteLine("--- Test sonuçları ---");
        Console.WriteLine($"Doğruluk (micro)     : {metrics.MicroAccuracy:P2}");
        Console.WriteLine($"Ortalama doğruluk    : {metrics.MacroAccuracy:P2} (sınıf ortalaması)");
        Console.WriteLine($"Log-loss             : {metrics.LogLoss:F4}");

        // Sınıf bazlı precision / recall / F1 ve örnek sayısı
        Console.WriteLine();
        Console.WriteLine($"{"Sınıf",-16} {"Kesinlik",9} {"Duyarlılık",11} {"F1",7} {"Adet",5}");
        for (int i = 0; i < n; i++)
        {
            double precision = cm.PerClassPrecision[i];
            double recall = cm.PerClassRecall[i];
            double f1 = precision + recall == 0 ? 0 : 2 * precision * recall / (precision + recall);
            int support = (int)cm.Counts[i].Sum();
            Console.WriteLine($"{Display(labels[i]),-16} {precision,9:P1} {recall,11:P1} {f1,7:F3} {support,5}");
        }

        // Karışıklık matrisi: satır = gerçek sınıf, sütun = tahmin
        Console.WriteLine();
        Console.WriteLine("Karışıklık matrisi (satır: gerçek, sütun: tahmin)");
        Console.Write($"{"",-16}");
        foreach (string label in labels)
            Console.Write($"{Display(label),17}");
        Console.WriteLine();
        for (int i = 0; i < n; i++)
        {
            Console.Write($"{Display(labels[i]),-16}");
            for (int j = 0; j < n; j++)
                Console.Write($"{cm.Counts[i][j],17:0}");
            Console.WriteLine();
        }
    }

    public static string Display(string label) =>
        TurkishNames.TryGetValue(label, out string? tr) ? $"{tr} ({label})" : label;
}
