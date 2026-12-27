# Setup.exe üretir: programı yayımlar (publish), zip'ler ve kurulum sihirbazının içine gömer.
# Kullanım:  powershell -ExecutionPolicy Bypass -File Kurulum\paketle.ps1
#
# Pakete girecek ayar dosyası Kurulum\appsettings.json'dur (.gitignore ile repo dışında tutulur).
# İçinde sadece ConnectionStrings bulunmalıdır; geliştiricinin kendi ayarları (API anahtarı, e-posta şifresi) pakete giremez.
param([string]$Ayar = "$PSScriptRoot\appsettings.json", [string]$Cikti = "$PSScriptRoot\..\publish")
$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot
if (-not (Test-Path $Ayar)) { throw "Paket ayarı yok: $Ayar (örnek: VeterinerCiftlik.UI\appsettings.ornek.json, sadece ConnectionStrings bölümü)" }
$bolumler = (Get-Content $Ayar -Raw -Encoding UTF8 | ConvertFrom-Json).PSObject.Properties.Name
if (@($bolumler) -join ',' -ne 'ConnectionStrings') { throw "Paket ayarında sadece ConnectionStrings olmalı, bulunan: $($bolumler -join ', ')" }

$gecici = Join-Path ([IO.Path]::GetTempPath()) ("vc-paket-" + [Guid]::NewGuid().ToString('N'))
$program = "$gecici\program"
New-Item -ItemType Directory -Force $program, $Cikti | Out-Null
try {
    dotnet publish "$kok\VeterinerCiftlik.UI\VeterinerCiftlik.UI.csproj" -c Release -r win-x64 --self-contained true -o $program -v q -nologo
    if ($LASTEXITCODE) { throw 'Yayımlama başarısız.' }
    Copy-Item $Ayar "$program\appsettings.json" -Force     # Geliştiricinin kendi ayar dosyasının yerine geçer.
    Copy-Item "$kok\VeterinerCiftlik.UI\appsettings.ornek.json" $program -Force
    Get-ChildItem $program -Filter *.pdb | Remove-Item

    $csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    $ortak = '/nologo', '/target:winexe', '/codepage:65001', '/optimize+', "/win32icon:$kok\VeterinerCiftlik.UI\uygulama.ico", "/win32manifest:$PSScriptRoot\uygulama.manifest"
    & $csc $ortak "/out:$program\Kaldir.exe" "$PSScriptRoot\Kaldir.cs"
    if ($LASTEXITCODE) { throw 'Kaldırıcı derlenemedi.' }

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($program, "$gecici\paket.zip", 'Optimal', $false)
    & $csc $ortak /platform:x64 /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/resource:$gecici\paket.zip,paket.zip" "/out:$Cikti\VeterinerCiftlik-Setup.exe" "$PSScriptRoot\Kurulum.cs"
    if ($LASTEXITCODE) { throw 'Kurulum sihirbazı derlenemedi.' }
    Get-Item "$Cikti\VeterinerCiftlik-Setup.exe" | Select-Object FullName, @{ n = 'MB'; e = { [math]::Round($_.Length / 1MB, 1) } }
}
finally { Remove-Item $gecici -Recurse -Force -ErrorAction SilentlyContinue }
