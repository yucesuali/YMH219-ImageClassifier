using System.Text;
using Trainer.Data;

namespace Trainer;

internal static class Program
{
    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Taş-Kağıt-Makas model eğitici ===");

        try
        {
            TrainerPaths paths = TrainerPaths.Locate();
            DatasetSplit split = new DatasetLoader(paths.Dataset).Load();

            Console.WriteLine($"Sınıflar : {string.Join(", ", split.Classes)}");
            Console.WriteLine($"Resimler : toplam {split.Total} | eğitim {split.Train.Count} | test {split.Test.Count}");
            return 0;
        }
        catch (TrainerException ex)
        {
            Console.Error.WriteLine($"Hata: {ex.Message}");
            return 1;
        }
    }
}
