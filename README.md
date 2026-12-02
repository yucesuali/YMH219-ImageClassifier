# YMH219-ImageClassifier – ML.NET ile Görüntü Sınıflandırma

Bir el hareketi resminin **Taş ✊, Kağıt ✋ veya Makas ✌** olduğunu tahmin eden Windows Forms uygulaması.
Model, ML.NET'in `ImageClassificationTrainer` sınıfıyla **MobileNetV2 transfer öğrenme** yöntemiyle kodla
eğitilmiştir (Model Builder kullanılmadı). Uygulama eğitilmiş modeli yükler; seçilen resmi gösterir, tahmin edilen
sınıfı, güven yüzdesini ve üç sınıfın olasılıklarını listeler. Bir klasördeki tüm resimleri toplu olarak tahmin
edebilir ve tahmin geçmişini `.txt` dosyasına kaydedebilir.

Çözüm iki projeden oluşur:

| Proje | Tür | Görev |
|---|---|---|
| `Trainer` | Konsol | Veri setini okur, eğitim/doğrulama/test ayrımı yapar, modeli eğitir, metrikleri yazar, `MLModel/rps-model.zip` dosyasını üretir |
| `ClassifierApp` | Windows Forms | Modeli yükler, tek resim ve klasör tahmini yapar, geçmişi tutar ve kaydeder |

## Kullanılan teknolojiler / NuGet paketleri

- C# / .NET 8 (`net8.0`, `net8.0-windows`), Windows Forms, `RollForward=Major` (daha yeni .NET çalışma zamanlarında da çalışır)
- **Microsoft.ML** 6.0.0 – ML.NET çekirdeği (`MLContext`, `PredictionEngine`, değerlendirme)
- **Microsoft.ML.Vision** 6.0.0 – `ImageClassificationTrainer` (MobileNetV2 transfer öğrenme)
- **Microsoft.ML.ImageAnalytics** 6.0.0 – `LoadRawImageBytes` ile resim dosyasını modele verme
- **SciSharp.TensorFlow.Redist** 2.11.4 – TensorFlow'un CPU sürümü yerel kütüphanesi
  (ML.NET 6'nın kullandığı TensorFlow.NET 0.100 sürümü TensorFlow 2.11 ister; eski 2.3.1 paketi bu sürümle çalışmaz)

## Kurulum ve çalıştırma

**Gereksinimler:** Windows 10/11 (64 bit), .NET 8 SDK veya daha yenisi, AVX destekli işlemci (TensorFlow için).
Eğitilmiş model repoda olduğundan uygulamayı çalıştırmak için veri seti indirmek **gerekmez**.

```powershell
git clone https://github.com/yucesuali/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet build
dotnet run --project ClassifierApp
```

Visual Studio ile: `ImageClassifier.sln` dosyasını açın, `ClassifierApp` projesini başlangıç projesi yapın ve çalıştırın.
Derleme sırasında `MLModel/rps-model.zip` uygulamanın çıktı klasörüne kopyalanır.

Denemek için repodaki `ornekler/` klasörü kullanılabilir: **Resim Aç** ile bir resim seçin ya da
**Klasör Tara** ile `ornekler` klasörünün tamamını tahmin edin.

### Modeli yeniden eğitme

```powershell
# 1) Veri setini indir (repo kökündeki dataset/ klasörüne; bu klasör .gitignore ile dışarıda)
powershell -ExecutionPolicy Bypass -File tools/veri-indir.ps1

# 2) Modeli eğit: metrikler konsola yazılır, model MLModel/rps-model.zip olarak kaydedilir
dotnet run --project Trainer

# 3) Uygulamayı yeniden derleyip çalıştır (yeni model çıktı klasörüne kopyalanır)
dotnet run --project ClassifierApp
```

- Eğitim çalışma klasörü (`workspace/`) her eğitimin başında silinip yeniden oluşturulur ve repoya girmez.
- İlk eğitimde ML.NET, MobileNetV2 ön eğitimli grafiğini (`mobilenet_v2.meta`, yaklaşık 24 MB) bir kez indirip
  geçici klasörde önbelleğe alır; sonraki eğitimler bu dosyayı yeniden indirmez.
- Bölme sabit tohumla yapıldığı için aynı veriyle her eğitim aynı eğitim/doğrulama/test kümelerini kullanır.

## Veri seti ve model

| Bilgi | Değer |
|---|---|
| Veri seti | Rock Paper Scissors Dataset (TensorFlow Datasets: `rock_paper_scissors`) |
| Hazırlayan | Laurence Moroney – <https://laurencemoroney.com/datasets.html> |
| Lisans | [Creative Commons Attribution 2.0 (CC BY 2.0)](https://creativecommons.org/licenses/by/2.0/) |
| Kullanılan paket | `rps-test-set.zip` – her sınıftan ada göre sıralı ilk 120 resim (300×300 PNG) |
| Kategori sayısı | **3** – `rock` (Taş), `paper` (Kağıt), `scissors` (Makas) |
| Görüntü sayısı | 360 (sınıf başına 120) → eğitim 252, doğrulama 36, test 72 (her sınıfta %70 / %10 / %20) |
| Model | MobileNetV2 transfer öğrenme, `ImageClassificationTrainer` (en fazla 60 tur, 10'luk küme, öğrenme oranı 0,01, doğrulama kümesine göre erken durdurma) |
| Eğitim ortamı | **CPU** – AMD Ryzen 7 8845HS (8 çekirdek / 16 iş parçacığı), GPU kullanılmadı, Windows 11, .NET 10 çalışma zamanı |
| Eğitim süresi | Yaklaşık 11–13 saniye (öznitelik çıkarma + eğitim + test; MobileNetV2 indirme süresi hariç) |
| Model dosyası | `MLModel/rps-model.zip` – 21,7 MB |

Veri seti repoya eklenmez; `tools/veri-indir.ps1` betiği kaynağından indirir. `ornekler/` klasöründeki 6 resim
(her sınıftan 2) aynı paketten alınmış, eğitim/test alt kümesine **girmeyen** resimlerdir; kaynak ve lisans bilgisi
[`ornekler/LISANS.md`](ornekler/LISANS.md) dosyasındadır.

### Test sonuçları

Eğitimde hiç kullanılmayan 72 test resmi üzerinde (`dotnet run --project Trainer` çıktısı):

```
Doğruluk (micro)     : %100,00
Ortalama doğruluk    : %100,00 (sınıf ortalaması)
Log-loss             : 0,0093

Sınıf             Kesinlik  Duyarlılık      F1  Adet
Kağıt (paper)       %100,0      %100,0   1,000    24
Taş (rock)          %100,0      %100,0   1,000    24
Makas (scissors)    %100,0      %100,0   1,000    24

Karışıklık matrisi (satır: gerçek, sütun: tahmin)
                    Kağıt (paper)       Taş (rock) Makas (scissors)
Kağıt (paper)                  24                0                0
Taş (rock)                      0               24                0
Makas (scissors)                0                0               24
```

## Uygulamanın temel özellikleri

- **Resim Aç:** JPG, PNG, BMP veya GIF resmi seçilir, büyük resim alanında (PictureBox) gösterilir ve tahmin edilir.
- **Sonuç kartı:** tahmin edilen sınıf simgesiyle (Taş ✊ / Kağıt ✋ / Makas ✌), güven yüzdesi kodla çizilmiş
  dairesel göstergede, üç sınıfın olasılıkları degrade ProgressBar'larla gösterilir.
- **Klasör Tara:** klasördeki tüm resimler arka planda sırayla tahmin edilir; ilerleme çubuğu, sayaç, sonuç listesi
  ve sınıf bazlı özet (ör. `ornekler: Kağıt 2 · Taş 2 · Makas 2`) gösterilir. Tarama **Taramayı Durdur** ile kesilebilir;
  okunamayan dosyalar taramayı durdurmaz, listede kırmızı satır olarak görünür.
- **Tahmin geçmişi:** her tahmin saat, dosya, tahmin ve güvenle listeye eklenir; listeden bir satır seçilince o resim
  ve sonucu yeniden gösterilir. **Geçmişi Kaydet** tüm sınıf olasılıklarıyla birlikte `.txt` dosyası oluşturur.
- **Durum ve butonlar:** model yüklenirken/yüklenemediğinde, tahmin ve tarama sırasında butonlar duruma göre
  aktif/pasif olur; sağ üstteki rozet model durumunu gösterir.
- **Hata yönetimi:** anlaşılır mesaj gösterilir, uygulama kapanmaz:

| Durum | Davranış |
|---|---|
| Model dosyası yok | "Model bulunamadı" mesajı, Trainer'ı çalıştırma önerisi; tahmin butonları pasif |
| Model bozuk/uyumsuz | "Model yüklenemedi" mesajı ve ayrıntı; tahmin butonları pasif |
| Resim bulunamadı | "Resim bulunamadı" mesajı |
| Geçersiz/bozuk resim veya desteklenmeyen tür | "Geçersiz resim" / "Desteklenmeyen dosya" mesajı |
| Boş ya da bulunamayan klasör | "Klasör boş" / "Klasör bulunamadı" mesajı |
| Geçmiş boşken veya dosya yazılamazsa | "Geçmiş boş" / "Geçmiş kaydedilemedi" mesajı |
| Beklenmeyen hata | Genel hata mesajı, uygulama çalışmaya devam eder |

## Ekran görüntüleri

**Tek resim tahmini** – resim, sonuç kartı, dairesel güven göstergesi, sınıf olasılıkları ve geçmiş:

![Tek resim tahmini](screenshots/screenshot1.png)

**Klasör taraması** – `ornekler` klasörünün toplu tahmini, ilerleme çubuğu, sonuç listesi ve sınıf özeti:

![Klasör taraması](screenshots/screenshot2.png)

## Proje yapısı

```
YMH219-ImageClassifier/
├── ImageClassifier.sln
├── Trainer/                      Konsol – model eğitimi
│   ├── Data/ImageData.cs         Resim yolu + etiket
│   ├── Data/DatasetSplit.cs      Eğitim / doğrulama / test listeleri
│   ├── Data/DatasetLoader.cs     Sınıf klasörlerini okuma, katmanlı ve sabit tohumlu bölme
│   ├── ModelTrainer.cs           ML.NET işlem hattı, eğitim, değerlendirme, kaydetme
│   ├── MetricsPrinter.cs         Doğruluk, sınıf bazlı metrikler, karışıklık matrisi
│   ├── TrainerPaths.cs           Repo kökü ve klasör yolları
│   └── Program.cs
├── ClassifierApp/                Windows Forms uygulaması
│   ├── Contracts/                ImageInput, ImageOutput (model giriş/çıkış sütunları)
│   ├── Core/                     ClassifierEngine (yükleme, tahmin, olasılıklar), FolderScanner (toplu tahmin),
│   │                             HistoryLogger (.txt kaydı), ImageFileValidator, ClassLabel, PredictionResult
│   ├── UI/                       Tema, degrade buton, kart, dairesel gösterge, degrade ProgressBar,
│   │                             koyu liste, durum rozeti, sonuç kartı
│   └── MainForm.cs               Olayları Core sınıflarına bağlayan ana pencere
├── MLModel/rps-model.zip         Eğitilmiş model
├── ornekler/                     Denemek için 6 resim + LISANS.md
├── screenshots/                  README ekran görüntüleri
└── tools/veri-indir.ps1          Veri setini indirme betiği
```

## Bilinen sınırlamalar / geliştirme notları

- Veri seti bilgisayarda üretilmiş (CGI) el resimlerinden oluşur; arka plan beyaz ve el ortalanmıştır. Test
  doğruluğunun %100 çıkması bu yüzden şaşırtıcı değildir; gerçek fotoğraflarda (karışık arka plan, farklı ışık,
  farklı açı) doğruluk belirgin biçimde düşebilir.
- Test kümesi küçüktür (72 resim) ve eğitimle aynı paketten gelir; sonuçlar genellemenin iyimser bir tahminidir.
- Model her zaman üç sınıftan birini seçer; el içermeyen bir resim için de bir tahmin üretir ("bilinmiyor" sınıfı yoktur).
- TensorFlow yerel kütüphanesi nedeniyle yalnızca 64 bit Windows ve AVX destekli işlemcilerde çalışır; eğitim CPU'da yapılır.
- TensorFlow BMP resimlerini doğrudan çözemediğinden bu tür dosyalar tahmin öncesinde geçici PNG'ye çevrilir.
- Klasör taramasında alt klasörler taranmaz.
- Geliştirme fikirleri: gerçek fotoğraflarla veri setini genişletme, veri artırma (döndürme, kırpma), bir
  "bilinmiyor" eşiği ekleme, kamera görüntüsünden canlı tahmin.

## Öğrenci

**Muhammed Ali Yücesu – 250541065**
Nesne Tabanlı Programlama (YMH 219) – ML.NET ile Görüntü Sınıflandırma ödevi
