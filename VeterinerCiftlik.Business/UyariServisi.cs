using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Uyarı kurallarını çalıştırır, üretilen uyarıları kaydeder ve listeler.</summary>
public class UyariServisi
{
    /// <summary>
    /// Çalışan kurallar. Hepsi UyariKurali türünde tutulur; servis hangisinin hangisi olduğunu bilmez,
    /// sadece Denetle'yi çağırır. Yeni kural eklemek = bu listeye bir satır.
    /// </summary>
    public static IReadOnlyList<UyariKurali> Kurallar { get; } = new List<UyariKurali>
    {
        new KiloKaybiKurali(),
        new DusukVerimKurali(),
        new AsiGecikmesiKurali(),
        new YemlemeEksikKurali(),
        new SutDususuKurali()
    };

    /// <summary>
    /// Bütün kuralları çalıştırır ve yeni uyarıları kaydeder. Eklenen uyarı sayısını döndürür.
    /// Her açılışta aynı uyarı tekrar tekrar oluşmasın diye iki durumda yenisi eklenmez:
    /// - aynı konuda okunmamış bir uyarı zaten varsa,
    /// - birebir aynı uyarı daha önce üretilip okunduysa (durum değişmemiş demektir).
    /// Durum değişirse (ör. kilo daha da düştü) mesaj da değişir ve yeni uyarı oluşur.
    /// </summary>
    public int KurallariCalistir()
    {
        UyariVerisi veri = VerileriOku();
        List<Uyari> bulunanlar = Kurallar.SelectMany(k => k.Denetle(veri)).ToList();

        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        List<Uyari> mevcutlar = repo.Listele();
        var acikKonular = mevcutlar.Where(u => !u.OkunduMu).Select(Konu).ToHashSet();
        var gorulenler = mevcutlar.Select(Tamami).ToHashSet();

        int eklenen = 0;
        foreach (Uyari uyari in bulunanlar)
        {
            if (gorulenler.Contains(Tamami(uyari)) || !acikKonular.Add(Konu(uyari)))
                continue;

            repo.Ekle(uyari);
            eklenen++;
        }

        isBirimi.Kaydet();
        return eklenen;
    }

    public List<Uyari> Listele(bool okunanlarDahil)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Uyari>()
            .Listele(okunanlarDahil ? null : u => !u.OkunduMu, u => u.Hayvan, u => u.Padok)
            .OrderBy(u => u.OkunduMu).ThenByDescending(u => u.OnemDerecesi).ThenByDescending(u => u.Tarih)
            .ToList();
    }

    public int OkunmamisSayisi()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Uyari>().Say(u => !u.OkunduMu);
    }

    public void OkunduIsaretle(IEnumerable<int> idler)
    {
        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        foreach (int id in idler)
        {
            if (repo.Getir(id) is Uyari uyari)
                uyari.OkunduMu = true;
        }
        isBirimi.Kaydet();
    }

    public void TumunuOkunduIsaretle()
    {
        using var isBirimi = new IsBirimi();
        foreach (Uyari uyari in isBirimi.Repo<Uyari>().Bul(u => !u.OkunduMu))
            uyari.OkunduMu = true;
        isBirimi.Kaydet();
    }

    public void Sil(IEnumerable<int> idler)
    {
        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        foreach (int id in idler)
        {
            if (repo.Getir(id) is Uyari uyari)
                repo.Sil(uyari);
        }
        isBirimi.Kaydet();
    }

    /// <summary>
    /// "Aynı konu" anahtarı: hayvana ait uyarıda tür + hayvan (rakamlar değişse de aynı sorun),
    /// gruba ait uyarıda tür + mesaj (mesaj grubu ve son kayıt tarihini içerir).
    /// </summary>
    private static string Konu(Uyari u) =>
        u.HayvanId is int hayvanId ? $"{u.Tur}|H{hayvanId}" : $"{u.Tur}|{u.Mesaj}";

    /// <summary>Birebir aynı uyarı: tür + hayvan + mesaj.</summary>
    private static string Tamami(Uyari u) => $"{u.Tur}|H{u.HayvanId}|{u.Mesaj}";

    /// <summary>Kuralların ihtiyaç duyduğu bütün kayıtlar bir kez okunur.</summary>
    private static UyariVerisi VerileriOku()
    {
        DateTime bugun = DateTime.Today;
        List<AsiKaydi> asilar = new AsiKaydiServisi().Listele(); // Sonraki doz durumu hesaplanmış gelir.

        using var isBirimi = new IsBirimi();
        List<Grup> gruplar = isBirimi.Repo<Grup>().Listele(null, g => g.Rasyon);
        var rasyonSatirlari = isBirimi.Repo<RasyonDetay>().Listele().ToLookup(d => d.RasyonId);
        foreach (Grup grup in gruplar.Where(g => g.Rasyon is not null))
            grup.Rasyon!.Detaylar = rasyonSatirlari[grup.Rasyon.Id].ToList();

        return new UyariVerisi
        {
            Bugun = bugun,
            Hayvanlar = isBirimi.Repo<Hayvan>().Listele(h => h.Durum == HayvanDurumu.Aktif, h => h.HayvanTuru, h => h.Grup),
            Tartimlar = isBirimi.Repo<Tartim>().Listele().ToLookup(t => t.HayvanId),
            SutKayitlari = isBirimi.Repo<SutKaydi>().Listele().ToLookup(s => s.HayvanId),
            Asilar = asilar,
            Gruplar = gruplar,
            Yemlemeler = isBirimi.Repo<YemlemeKaydi>().Listele(y => y.Tarih >= bugun.AddDays(-30)).ToLookup(y => y.GrupId)
        };
    }
}
