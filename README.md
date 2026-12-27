# Veteriner Çiftlik Yönetim Sistemi

Nesne Tabanlı Programlama (YMH219) dersi bireysel dönem projesi.

Büyükbaş, küçükbaş, kanatlı (tavuk) ve at yetiştiren, **besi odaklı** tek bir çiftliğin yönetimi için masaüstü uygulaması. Hayvan kayıtları, grup bazlı yemleme, tartım ile canlı ağırlık artışı, yem dönüşüm oranı, süt, sağlık ve aşı takibi yapılır. Yapay zeka destekli bir veteriner asistanı ve kural tabanlı bir uyarı sistemi bulunur.

## Ekran Görüntüleri

Görüntülerdeki kayıtlar örnek veridir.

**Ana sayfa:** hayvan sayısı, bugünkü süt, okunmamış uyarılar ve yaklaşan aşılar tek ekranda

![Ana sayfa](docs/ekranlar/anasayfa.png)

| | |
|---|---|
| **Hayvanlar** ![Hayvanlar](docs/ekranlar/hayvanlar.png) | **Süt kayıtları ve verim grafiği** ![Süt kayıtları](docs/ekranlar/sut.png) |
| **Tartımlar ve ağırlık grafiği** ![Tartımlar](docs/ekranlar/tartim.png) | **Besi performansı** ![Besi performansı](docs/ekranlar/besi.png) |
| **Sağlık kayıtları (veteriner kilidi)** ![Sağlık kayıtları](docs/ekranlar/saglik.png) | **Uyarılar** ![Uyarılar](docs/ekranlar/uyarilar.png) |

## Teknolojiler

- C# / .NET, **Windows Forms**
- **DevExpress** WinForms bileşenleri (Ribbon, Grid, Layout, Chart, XtraReports)
- **SQL Server LocalDB** + **Entity Framework Core** (Code-First)
- Yapay zeka: LLM API (HttpClient ile)

## Mimari

Katmanlı mimari kullanılmıştır. Her katman yalnızca bir alttakini tanır:

```
VeterinerCiftlik.UI          → Formlar (WinForms + DevExpress)
        ↓
VeterinerCiftlik.Business    → Servisler, doğrulama, uyarı kuralları, yapay zeka servisi
        ↓
VeterinerCiftlik.DataAccess  → EF Core DbContext, generic Repository
        ↓
VeterinerCiftlik.Entities    → Tablo sınıfları ve enum'lar
```

## Kurulum

### Kurulum programı (setup)

`Kurulum\paketle.ps1` programı yayınlar ve tek dosyalık `publish\VeterinerCiftlik-Setup.exe` dosyasını üretir:

```powershell
powershell -ExecutionPolicy Bypass -File Kurulum\paketle.ps1
```

- Önce `Kurulum\appsettings.json` oluşturulur; içinde yalnızca `ConnectionStrings` bölümü bulunur (bu dosya da repoya girmez).
- Hedef bilgisayarda .NET gerekmez; Windows 10 / 11 (64 bit) ve SQL Server LocalDB yeterlidir (kurulum LocalDB'yi denetler).
- Yönetici izni istemez, Başlat menüsüne kısayol ekler, Windows Ayarlar > Uygulamalar'dan kaldırılır.
- Pakete API anahtarı ya da şifre girmez; betik ayar dosyasında bunları görürse durur.
- Dosya imzalı değildir, Windows SmartScreen uyarabilir ("Ek bilgi" > "Yine de çalıştır").

### Kaynak koddan çalıştırma

Gereksinimler: Visual Studio, .NET 10 SDK, SQL Server LocalDB, DevExpress WinForms.

1. Repoyu klonlayın ve Visual Studio ile `VeterinerCiftlik.sln` dosyasını açın.
2. Bağlantı dizesi repoya dahil **değildir**. Örnek ayar dosyasını `appsettings.json` adıyla kopyalayın
   (bu dosya `.gitignore` ile repodan hariç tutulur):
   ```powershell
   Copy-Item VeterinerCiftlik.UI\appsettings.ornek.json VeterinerCiftlik.UI\appsettings.json
   ```
3. `appsettings.json` içinde `ConnectionStrings` bölümündeki `VeterinerCiftlik` satırına kendi SQL Server
   bağlantı dizenizi yazın. LocalDB için sunucu adı `(localdb)\MSSQLLocalDB`, kimlik doğrulama Windows'tur
   (JSON içinde `\` işareti `\\` olarak yazılır).
4. `VeterinerCiftlik.UI` projesini başlangıç projesi yapıp çalıştırın.

Veritabanını program ilk açılışta kendisi oluşturur; yeni bir migration geldiğinde de kendisi günceller.

Beklenmeyen hatalar `%LocalAppData%\VeterinerCiftlik\hatalar.log` dosyasına yazılır.

### Testler

İş kurallarının birim testleri (xUnit) `VeterinerCiftlik.Tests` projesindedir. Uyarı kuralları (kilo kaybı, düşük verim,
süt düşüşü, eksik yemleme), entity doğrulamaları, ana sayfa özeti ve veteriner şifresi veritabanı olmadan sınanır:

```powershell
dotnet test VeterinerCiftlik.Tests
```

### Yapay zeka kurulumu (isteğe bağlı)

Yapay zeka özellikleri (Veteriner Asistanı) bir API anahtarı ister. Anahtar yoksa program
normal çalışır, sadece bu özellikler kapalı kalır.

İki sağlayıcı desteklenir (ikisi de `IYapayZekaServisi` arayüzünü uygular):

| Sağlayıcı | Anahtar | Varsayılan model | Not |
|---|---|---|---|
| **Gemini** | [Google AI Studio](https://aistudio.google.com) → API Keys | `gemini-4-hydrogen` | Ücretsiz katman var; ücretsiz katmanda gönderilen içerik Google ürünlerini geliştirmek için kullanılabilir. |
| **Claude** | [Anthropic Console](https://platform.claude.com) | `claude-opus-5-5` | Ücretli (Claude Pro aboneliği API erişimi içermez). |

1. Seçtiğiniz sağlayıcıdan bir API anahtarı alın.
2. Anahtarı **repoya girmeyen** `VeterinerCiftlik.UI\appsettings.json` dosyasına yazın
   (`ConnectionStrings` bölümünden sonra virgül koymayı unutmayın):
   ```json
   "YapayZeka": {
     "Saglayici": "Gemini",
     "ApiAnahtari": "BURAYA-ANAHTAR",
     "Model": ""
   }
   ```
   `Saglayici` için `"Gemini"` ya da `"Claude"` yazılır; `Model` boş bırakılırsa varsayılan model kullanılır.
3. Programı yeniden başlatın. Veteriner Asistanı ekranının üstünde kullanılan sağlayıcı yazar.

> API anahtarını asla `appsettings.ornek.json` dosyasına ya da koda yazmayın; repo herkese açıktır.
> `appsettings.json` dosyası `.gitignore` ile repodan hariç tutulur.

Yapay zekaya her soruda çiftliğin güncel özeti (sürü, gruplar, besi performansı, süt, sağlık,
aşı ve uyarılar) gönderilir; soruda geçen küpe numaralarının ayrıntılı geçmişi de eklenir.

### E-posta kurulumu (isteğe bağlı, aşı hatırlatmaları için)

Aşı hatırlatmaları her zaman uygulamada (Sağlık > Aşı Hatırlatmaları ve sağ alttaki bildirim) görünür.
Çiftçiye ve veterinere e-postayla da gitmesi için `VeterinerCiftlik.UI\appsettings.json` dosyasına
`appsettings.ornek.json`'daki `"Eposta"` bölümünü kopyalayıp doldurun:

```json
"Eposta": {
  "SmtpSunucu": "smtp.gmail.com",
  "Port": 587,
  "SslKullan": true,
  "Kullanici": "gonderen@gmail.com",
  "Sifre": "UYGULAMA-SIFRESI",
  "GonderenAdres": "gonderen@gmail.com",
  "GonderenAdi": "Veteriner Çiftlik",
  "CiftciAdresi": "ciftci@ornek.com",
  "VeterinerAdresi": "veteriner@ornek.com",
  "PickupKlasoru": ""
}
```

- Gmail'de normal şifre çalışmaz: Google hesabında 2 adımlı doğrulamayı açıp bir **uygulama şifresi** oluşturun.
- `PickupKlasoru` doluysa e-postalar gönderilmez, o klasöre `.eml` dosyası olarak yazılır (internetsiz deneme için).
- Gönderilemeyen e-postalar sonraki kontrolde (saatte bir) tekrar denenir.

> Şifreyi asla `appsettings.ornek.json` dosyasına ya da koda yazmayın.

## Geliştirme Durumu

- [x] Katmanlı solution yapısı
- [x] Entity sınıfları
- [x] DbContext ve ilk migration
- [x] Ribbon menülü ana form
- [x] Hayvan CRUD ekranı
- [x] Padok, grup ve hayvan türü ekranları
- [x] Yem ve rasyon ekranları, gruba rasyon atama
- [x] Tavuk ve at desteği: yemler hayvan kategorisine (Büyükbaş, Küçükbaş, Kanatlı, Tek Tırnaklı) bağlanır, boş = ortak yem; yem ekranında kategoriye göre filtre; gruba sadece kategorisine uygun yem ve rasyon verilebilir
- [x] Kategoriye göre hayvan kaydı: büyükbaş / küçükbaş küpe numarasıyla, at adıyla, kanatlılar sürü olarak (sürü adı + adet; kilolar hayvan başı ortalama); hayvan ekranında kategori filtresi; grup, padok ve yemleme sayıları adetle
- [x] Besi takibi: tartım (günlük canlı ağırlık artışı), yemleme (stoktan düşme)
- [x] Süt takibi: ayrı "Süt" sekmesi; laktasyonlar (kaçıncı laktasyon, başlangıç, bitiş, kuru dönem, ortalama günlük verim) ve laktasyona bağlı günlük verim; sadece büyükbaş ve küçükbaş dişiler
- [x] Besi performans raporu: günlük artış, yem dönüşüm oranı, Excel'e aktarma, yazdırılabilir XtraReports raporu
- [x] Sağlık ve aşı takibi: kategori → küpe no / kümes / ad seçilerek sağlık kayıtları (olay anındaki grubuyla), aşı kayıtları (kümeste "verilen ilaç")
- [x] Veteriner kilidi: sağlık verilerini (sağlık kaydı, aşı, tohumlama, aşı programı) sadece veteriner hekim değiştirebilir, çiftçi görüntüler; Yeni / Düzenle / Sil kilit ekranını açar, kural iş katmanında da denetlenir; şifre PBKDF2 özeti olarak saklanır, 5 hatalı denemede 30 sn bekleme; şifre, mevcut şifre girilerek her zaman değiştirilebilir; Sağlık > Veteriner Girişi / Kilitle / Şifre Değiştir
- [x] Aşı programı ve yapay zeka aşı hatırlatmaları: her tür için aşı ve tekrar aralığı (ör. Sığır – Şap – 180 günde bir); aşı tarihine 3 gün kala yapay zeka çiftçiye ve veterinere ayrı bildirim yazar, uygulamada gösterir ve e-postayla gönderir (açılışta ve saatte bir kontrol; aynı aşı iki kez hatırlatılmaz)
- [x] Tohumlama (büyükbaş): suni tohumlama / doğal aşım, boğa / sperma, gebelik kontrolü ve sonucu, beklenen doğum tarihi (+283 gün); gebe ineğe doğumdan önce yeni tohumlama girilemez
- [x] Uyarı sistemi: kural tabanlı uyarılar (kilo kaybı, düşük verim, eksik yemleme, süt düşüşü)
- [x] Yapay zeka altyapısı (`IYapayZekaServisi`: Gemini ve Claude) ve Veteriner Asistanı sohbet ekranı
- [x] Uyarılara yapay zeka yorumu (açılışta otomatik, her uyarının altında)
- [x] Haftalık yapay zeka raporu (açılışta 7 günde bir) ve hayvan raporu
- [x] Süt ve tartım ekranlarında seçili hayvanın zaman grafiği
- [x] İlk açılışta otomatik veritabanı kurulumu, Türkçe hata mesajları ve hata günlüğü
- [x] Küçük ekrana uyum: pencere alçaksa şerit tek satıra iner
- [x] Ana sayfa: özet kartları, son 30 günün süt grafiği, türlere göre hayvan sayısı ve okunmamış uyarılar; karta ya da uyarıya tıklayınca ilgili ekran açılır
- [x] Anlamlı renkler: kilo kaybı kırmızı, yavaş artış turuncu, yeterli artış yeşil; gebelik ve hayvan durumu renkli
- [x] Birim testleri
- [x] Kurulum programı (setup.exe) ve kaldırma
- [ ] (Bonus) Kamera modülü
