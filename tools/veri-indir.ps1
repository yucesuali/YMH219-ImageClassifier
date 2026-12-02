<#
    Taş-Kağıt-Makas (Rock Paper Scissors) veri setini indirir.

    Kaynak : TensorFlow Datasets "rock_paper_scissors" – Laurence Moroney
             https://laurencemoroney.com/datasets.html
    Lisans : CC BY 2.0 (atıf: Laurence Moroney)

    Veri setinin küçük olan "rps-test-set.zip" paketi (sınıf başına 124 resim) indirilir,
    her sınıftan ilk N resim (ada göre sıralı) repo kökündeki dataset/<sınıf>/ klasörüne kopyalanır.
    Eğitim/test ayrımı Trainer projesi tarafından yapılır.

    Kullanım (repo kökünden):
        powershell -ExecutionPolicy Bypass -File tools/veri-indir.ps1
        powershell -ExecutionPolicy Bypass -File tools/veri-indir.ps1 -SinifBasinaAdet 100
#>
param(
    [int]$SinifBasinaAdet = 120
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'   # Invoke-WebRequest çok daha hızlı çalışır

$url = 'https://storage.googleapis.com/download.tensorflow.org/data/rps-test-set.zip'
$siniflar = @('rock', 'paper', 'scissors')

# Repo kökü: bu betiğin bir üst klasörü
$repoKoku = Split-Path -Parent $PSScriptRoot
$hedef = Join-Path $repoKoku 'dataset'
$gecici = Join-Path ([IO.Path]::GetTempPath()) ('rps-indir-' + [guid]::NewGuid().ToString('N'))

try {
    New-Item -ItemType Directory -Force $gecici | Out-Null
    $zip = Join-Path $gecici 'rps-test-set.zip'

    Write-Host "İndiriliyor: $url"
    Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing

    Write-Host 'Arşiv açılıyor...'
    $acik = Join-Path $gecici 'acik'
    Expand-Archive -Path $zip -DestinationPath $acik -Force

    # Eski veri silinir, her çalıştırmada aynı alt küme oluşur
    if (Test-Path $hedef) { Remove-Item -Recurse -Force $hedef }

    foreach ($sinif in $siniflar) {
        $kaynak = Get-ChildItem -Path $acik -Directory -Recurse | Where-Object { $_.Name -eq $sinif } | Select-Object -First 1
        if (-not $kaynak) { throw "Arşivde '$sinif' klasörü bulunamadı." }

        $dosyalar = Get-ChildItem -Path $kaynak.FullName -File -Include *.png, *.jpg, *.jpeg -Recurse |
            Sort-Object Name | Select-Object -First $SinifBasinaAdet

        $sinifKlasoru = Join-Path $hedef $sinif
        New-Item -ItemType Directory -Force $sinifKlasoru | Out-Null
        $dosyalar | Copy-Item -Destination $sinifKlasoru
        Write-Host ("{0,-9}: {1} resim" -f $sinif, $dosyalar.Count)
    }

    Write-Host "Tamamlandı. Veri seti: dataset/ (repoya eklenmez)"
}
catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    if (Test-Path $gecici) { Remove-Item -Recurse -Force $gecici }
}
