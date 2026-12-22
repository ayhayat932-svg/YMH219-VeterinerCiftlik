using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Tests;

/// <summary>
/// Testler için elle hazırlanmış veri üretir. Kurallar veritabanına değil <see cref="UyariVerisi"/> nesnesine
/// baktığı için testlerde veritabanı gerekmez.
/// </summary>
internal static class VeriYardimcisi
{
    internal static readonly DateTime Bugun = DateTime.Today;

    internal static DateTime GunOnce(int gun) => Bugun.AddDays(-gun);

    internal static Grup Grup(GrupAmaci amac = GrupAmaci.Besi, decimal? rasyonKg = null)
    {
        var grup = new Grup { Id = 1, Ad = "Deneme Grubu", Amac = amac, PadokId = 7 };
        if (rasyonKg is decimal kg)
            grup.Rasyon = new Rasyon { Ad = "Deneme Rasyonu", Detaylar = [new RasyonDetay { HayvanBasiGunlukKg = kg }] };
        return grup;
    }

    internal static Hayvan Hayvan(Grup? grup = null, decimal girisKilosu = 300, int girisGunOnce = 200,
        HayvanKategorisi kategori = HayvanKategorisi.Buyukbas, int adet = 1) => new()
    {
        Id = 1,
        KupeNo = "TR-1",
        Adet = adet,
        GirisTarihi = GunOnce(girisGunOnce),
        GirisKilosu = girisKilosu,
        HayvanTuru = new HayvanTuru { Ad = "Deneme Türü", Kategori = kategori },
        Grup = grup,
        GrupId = grup?.Id
    };

    internal static Tartim Tartim(int gunOnce, decimal kilo) =>
        new() { HayvanId = 1, Tarih = GunOnce(gunOnce), Kilo = kilo };

    internal static SutKaydi Sut(int gunOnce, decimal litre, int laktasyonId = 1) =>
        new() { HayvanId = 1, Tarih = GunOnce(gunOnce), GunlukVerimLt = litre, LaktasyonId = laktasyonId };

    internal static YemlemeKaydi Yemleme(int gunOnce, decimal toplamKg, int hayvanSayisi) =>
        new() { GrupId = 1, Tarih = GunOnce(gunOnce), ToplamKg = toplamKg, HayvanSayisi = hayvanSayisi };

    /// <summary>Tek hayvanlı (ve varsa onun grubuyla) bir çiftlikte kuralı çalıştırır.</summary>
    internal static List<Uyari> Calistir(UyariKurali kural, Hayvan hayvan, Tartim[]? tartimlar = null,
        SutKaydi[]? sutler = null, YemlemeKaydi[]? yemlemeler = null) =>
        kural.Denetle(new UyariVerisi
        {
            Bugun = Bugun,
            Hayvanlar = [hayvan],
            Gruplar = hayvan.Grup is null ? [] : [hayvan.Grup],
            Tartimlar = (tartimlar ?? []).ToLookup(t => t.HayvanId),
            SutKayitlari = (sutler ?? []).ToLookup(s => s.HayvanId),
            Yemlemeler = (yemlemeler ?? []).ToLookup(y => y.GrupId)
        }).ToList();
}
