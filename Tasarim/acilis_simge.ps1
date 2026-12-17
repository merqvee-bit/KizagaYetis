# Açılış ekranı resmi (Toyzz Shop logosu + "Kızağa Yetiş!") ve elfin yüzünden simge üretir.
# Çıktılar:
#   KizagaYetis/Assets/_Oyun/Sprites/Logo/AcilisEkrani.png  -> Windows açılış ekranı (SahneKurucu.AcilisAyarla)
#   KizagaYetis/Assets/_Oyun/Sprites/Logo/ElfSimgesi.png    -> .exe simgesi
#   KizagaYetis/Assets/WebGLTemplates/KizagaYetis/TemplateData/acilis.png, simge.png -> tarayıcı yükleme ekranı ve sekme simgesi
# Çalıştırma (proje kökünden): powershell -File Tasarim/acilis_simge.ps1   sonra Unity'de "Sahneleri yeniden kur".
Add-Type -AssemblyName System.Drawing
$kok = Split-Path $PSScriptRoot -Parent
$proje = Join-Path $kok 'KizagaYetis'
$logoKlasoru = Join-Path $proje 'Assets/_Oyun/Sprites/Logo'
$sablon = Join-Path $proje 'Assets/WebGLTemplates/KizagaYetis/TemplateData'
New-Item -ItemType Directory -Force $logoKlasoru, $sablon | Out-Null

function Get-YuvarlakKose([float]$x, [float]$y, [float]$en, [float]$boy, [float]$r) {
    $yol = New-Object System.Drawing.Drawing2D.GraphicsPath
    $yol.AddArc($x, $y, 2 * $r, 2 * $r, 180, 90)
    $yol.AddArc($x + $en - 2 * $r, $y, 2 * $r, 2 * $r, 270, 90)
    $yol.AddArc($x + $en - 2 * $r, $y + $boy - 2 * $r, 2 * $r, 2 * $r, 0, 90)
    $yol.AddArc($x, $y + $boy - 2 * $r, 2 * $r, 2 * $r, 90, 90)
    $yol.CloseFigure()
    return $yol
}

function New-Tuval([int]$en, [int]$boy) {
    $resim = New-Object System.Drawing.Bitmap $en, $boy, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $kalem = [System.Drawing.Graphics]::FromImage($resim)
    $kalem.SmoothingMode = 'AntiAlias'
    $kalem.InterpolationMode = 'HighQualityBicubic'
    $kalem.PixelOffsetMode = 'HighQuality'
    return $resim, $kalem
}

# --- Logo: çevresindeki beyaz boşluk kesilir ---
$logo = [System.Drawing.Bitmap]::FromFile((Join-Path $kok 'Tasarim/Logo/ToyzzShop.png'))
$sol = $logo.Width; $sag = 0; $ust = $logo.Height; $alt = 0
for ($y = 0; $y -lt $logo.Height; $y++) {
    for ($x = 0; $x -lt $logo.Width; $x++) {
        $c = $logo.GetPixel($x, $y)
        if ($c.A -lt 20 -or ($c.R -gt 245 -and $c.G -gt 245 -and $c.B -gt 245)) { continue }
        if ($x -lt $sol) { $sol = $x }; if ($x -gt $sag) { $sag = $x }
        if ($y -lt $ust) { $ust = $y }; if ($y -gt $alt) { $alt = $y }
    }
}
$logoAlani = [System.Drawing.Rectangle]::new($sol, $ust, $sag - $sol + 1, $alt - $ust + 1)

# --- Açılış ekranı: beyaz kartta logo, altında oyunun adı (saydam zemin) ---
$fontlar = New-Object System.Drawing.Text.PrivateFontCollection
$fontlar.AddFontFile((Join-Path $proje 'Assets/_Oyun/Fonts/Fredoka-Turkce.ttf'))
$aile = $fontlar.Families[0]

$tuvalEni = 1400; $tuvalBoyu = 720
$resim, $kalem = New-Tuval $tuvalEni $tuvalBoyu
$kartEni = 760; $kartBoyu = [int](($kartEni - 70) / ($logoAlani.Width / $logoAlani.Height) + 70)
$kartX = ($tuvalEni - $kartEni) / 2; $kartY = 20
$kenar = Get-YuvarlakKose ($kartX - 10) ($kartY - 10) ($kartEni + 20) ($kartBoyu + 20) 56
$kalem.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#FF5C7A'))), $kenar)
$kart = Get-YuvarlakKose $kartX $kartY $kartEni $kartBoyu 48
$kalem.FillPath([System.Drawing.Brushes]::White, $kart)
$kalem.DrawImage($logo, [System.Drawing.RectangleF]::new($kartX + 35, $kartY + 35, $kartEni - 70, $kartBoyu - 70), [System.Drawing.RectangleF]$logoAlani, 'Pixel')

$yazi = New-Object System.Drawing.Drawing2D.GraphicsPath
$bicim = New-Object System.Drawing.StringFormat
$bicim.Alignment = 'Center'
$yazi.AddString('Kızağa Yetiş!', $aile, 0, 190, [System.Drawing.RectangleF]::new(0, $kartY + $kartBoyu + 50, $tuvalEni, 280), $bicim)
$beyaz = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), 34
$beyaz.LineJoin = 'Round'
$kalem.DrawPath($beyaz, $yazi)
$kirmizi = [System.Drawing.ColorTranslator]::FromHtml('#FF3B47')
$kalin = New-Object System.Drawing.Pen $kirmizi, 7  # Fredoka Regular'ı oyundaki gibi kalınlaştırır
$kalin.LineJoin = 'Round'
$kalem.DrawPath($kalin, $yazi)
$kalem.FillPath((New-Object System.Drawing.SolidBrush $kirmizi), $yazi)
$resim.Save((Join-Path $logoKlasoru 'AcilisEkrani.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$resim.Save((Join-Path $sablon 'acilis.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$kalem.Dispose(); $resim.Dispose()

# --- Simge: gece mavisi yuvarlak kare içinde elfin başı ---
$karakter = Join-Path $proje 'Assets/_Oyun/Sprites/Karakter'
$elf, $elfKalem = New-Tuval 881 933
foreach ($kat in 'Elf_Alt', 'Elf_Bebekler', 'Elf_Ust') {
    $parca = [System.Drawing.Image]::FromFile((Join-Path $karakter "$kat.png"))
    $elfKalem.DrawImage($parca, 0, 0, 881, 933)
    $parca.Dispose()
}
$elfKalem.Dispose()

$simge, $simgeKalem = New-Tuval 256 256
$zemin = Get-YuvarlakKose 4 4 248 248 56
$simgeKalem.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#4752B4'))), $zemin)
$simgeKalem.SetClip($zemin)
$kaynak = New-Object System.Drawing.Rectangle 0, 20, 881, 760  # başı ve yakası
$simgeKalem.DrawImage($elf, (New-Object System.Drawing.Rectangle 6, 26, 244, 210), $kaynak, 'Pixel')
$simgeKalem.ResetClip()
$simge.Save((Join-Path $logoKlasoru 'ElfSimgesi.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$simge.Save((Join-Path $sablon 'simge.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$simgeKalem.Dispose(); $simge.Dispose(); $elf.Dispose(); $logo.Dispose()
Write-Output "Acilis ve simge yazildi."
