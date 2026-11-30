# Veteriner Çiftlik Yönetim Sistemi

Nesne Tabanlı Programlama (YMH219) dersi bireysel dönem projesi.

Büyükbaş ve küçükbaş hayvan yetiştiren, **besi odaklı** tek bir çiftliğin yönetimi için masaüstü uygulaması. Hayvan kayıtları, grup bazlı yemleme, tartım ile canlı ağırlık artışı, yem dönüşüm oranı, süt, sağlık ve aşı takibi yapılır. Yapay zeka destekli bir veteriner asistanı ve kural tabanlı bir uyarı sistemi bulunur.

## Teknolojiler

- C# / .NET, **Windows Forms**
- **DevExpress** WinForms bileşenleri (Ribbon, Grid, Layout, XtraReports)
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

> Proje geliştirme aşamasındadır, adımlar ilerledikçe güncellenecektir.

1. Repoyu klonlayın.
2. Visual Studio ile `VeterinerCiftlik.sln` dosyasını açın.
3. Bağlantı dizesi ve API anahtarı repoya dahil **değildir**. Kurulum adımları ayar dosyası eklendiğinde burada açıklanacaktır.

## Geliştirme Durumu

- [x] Katmanlı solution yapısı
- [x] Entity sınıfları
- [ ] DbContext ve ilk migration
- [ ] Ribbon menülü ana form
- [ ] Hayvan CRUD ekranı
- [ ] Besi takibi (tartım, yemleme, yem dönüşüm oranı)
- [ ] Sağlık ve aşı takibi
- [ ] Uyarı sistemi
- [ ] Yapay zeka asistanı ve periyodik rapor
- [ ] Raporlama
- [ ] (Bonus) Kamera modülü
