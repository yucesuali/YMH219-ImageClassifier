using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using Trainer.Data;

namespace Trainer;

internal static class Program
{
    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Taş-Kağıt-Makas model eğitici (ML.NET + MobileNetV2) ===");

        try
        {
            TrainerPaths paths = TrainerPaths.Locate();
            PrintEnvironment();

            // 1) Veri seti ve eğitim/test ayrımı
            DatasetSplit split = new DatasetLoader(paths.Dataset).Load();
            Console.WriteLine($"Sınıflar  : {string.Join(", ", split.Classes.Select(MetricsPrinter.Display))}");
            Console.WriteLine($"Resimler  : toplam {split.Total} | eğitim {split.Train.Count} | doğrulama {split.Validation.Count} | test {split.Test.Count}");
            Console.WriteLine();

            // 2) Eğitim ve değerlendirme
            var trainer = new ModelTrainer(paths.Workspace);
            Console.WriteLine($"Eğitim başlıyor (çalışma klasörü temizlendi: {paths.Relative(paths.Workspace)}/)");
            Stopwatch watch = Stopwatch.StartNew();
            TrainingResult result = trainer.Train(split);
            watch.Stop();
            Console.WriteLine($"Eğitim + değerlendirme süresi: {watch.Elapsed.TotalSeconds:F1} sn");

            MetricsPrinter.Print(result.Metrics, result.Labels);

            // 3) Modeli kaydet
            trainer.Save(result, paths.ModelFile);
            double sizeMb = new FileInfo(paths.ModelFile).Length / 1024d / 1024d;
            Console.WriteLine();
            Console.WriteLine($"Model kaydedildi: {paths.Relative(paths.ModelFile)} ({sizeMb:F1} MB)");
            return 0;
        }
        catch (TrainerException ex)
        {
            Console.Error.WriteLine($"Hata: {ex.Message}");
            return 1;
        }
        catch (Exception ex)
        {
            // TensorFlow/ML.NET kaynaklı beklenmeyen hatalar
            Console.Error.WriteLine("Eğitim sırasında beklenmeyen bir hata oluştu:");
            Console.Error.WriteLine($"  {ex.GetType().Name}: {ex.Message}");
            return 2;
        }
    }

    // README'deki "eğitim ortamı" bilgisi için işlemci ve sistem bilgisi
    private static void PrintEnvironment()
    {
        Console.WriteLine($"İşlemci   : {GetCpuName()} ({Environment.ProcessorCount} mantıksal çekirdek), GPU kullanılmıyor");
        Console.WriteLine($"Sistem    : {RuntimeInformation.OSDescription}, .NET {Environment.Version}");
    }

    private static string GetCpuName()
    {
        if (!OperatingSystem.IsWindows())
            return RuntimeInformation.ProcessArchitecture.ToString();
        try
        {
            using RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            return (key?.GetValue("ProcessorNameString") as string)?.Trim() ?? "Bilinmiyor";
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException)
        {
            return "Bilinmiyor";
        }
    }
}
