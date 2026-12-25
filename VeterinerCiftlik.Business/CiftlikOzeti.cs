using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Bir günde sağılan toplam süt (bütün hayvanlar).</summary>
public record GunlukSut(DateTime Tarih, decimal Litre);

/// <summary>Bir türdeki aktif hayvan sayısı.</summary>
public record TurSayisi(string Tur, int Adet);

/// <summary>
/// Ana sayfada gösterilen özet. Veritabanı tablosu değildir; eldeki kayıtlardan hesaplanır.
/// Hesap veritabanına dokunmaz, bu yüzden elle hazırlanmış kayıtlarla test edilebilir.
/// </summary>
public class CiftlikOzeti
{
    /// <summary>Süt grafiğinin kapsadığı gün sayısı (bugün dahil).</summary>
    public const int SutGunSayisi = 30;

    /// <summary>Tek tek kaydedilen hayvanlar (büyükbaş, küçükbaş, at).</summary>
    public int TekHayvanSayisi { get; private init; }

    /// <summary>Sürü olarak kaydedilen kanatlılar (sürülerin adet toplamı).</summary>
    public int KanatliSayisi { get; private init; }

    public int ToplamHayvan => TekHayvanSayisi + KanatliSayisi;

    /// <summary>Kanatlılar hariç, çoktan aza. (Binlerce tavuk yanında sığır sayısı grafikte görünmez olurdu.)</summary>
    public IReadOnlyList<TurSayisi> TurDagilimi { get; private init; } = [];

    /// <summary>Son 30 günün süt kaydı girilen günleri, eskiden yeniye.</summary>
    public IReadOnlyList<GunlukSut> SonGunlerinSutu { get; private init; } = [];

    /// <summary>Bugün girilen süt; bugün hiç kayıt yoksa null.</summary>
    public decimal? BugunkuSut { get; private init; }

    /// <summary>Bugünden önceki en yakın süt günü (karşılaştırmak için); son 30 günde yoksa null.</summary>
    public GunlukSut? OncekiSut { get; private init; }

    /// <summary>Okunmamış uyarılar, önemliden önemsize.</summary>
    public IReadOnlyList<Uyari> Uyarilar { get; private init; } = [];

    /// <summary>Tarihi 3 gün içinde gelen ya da geçmiş aşı sayısı.</summary>
    public int YaklasanAsi { get; private init; }

    /// <summary>Bunlardan tarihi geçmiş olanlar.</summary>
    public int GecikenAsi { get; private init; }

    internal static CiftlikOzeti Hesapla(DateTime bugun, IReadOnlyList<Hayvan> aktifHayvanlar, IEnumerable<SutKaydi> sutler,
        IReadOnlyList<Uyari> okunmamisUyarilar, IReadOnlyList<YaklasanAsi> asilar)
    {
        var tekler = aktifHayvanlar.Where(h => !h.HayvanTuru.Kategori.SuruOlarakTutulurMu()).ToList();
        List<GunlukSut> gunler = sutler
            .Where(s => s.Tarih.Date > bugun.Date.AddDays(-SutGunSayisi) && s.Tarih.Date <= bugun.Date)
            .GroupBy(s => s.Tarih.Date)
            .Select(g => new GunlukSut(g.Key, g.Sum(s => s.GunlukVerimLt)))
            .OrderBy(g => g.Tarih)
            .ToList();

        return new CiftlikOzeti
        {
            TekHayvanSayisi = tekler.Sum(h => h.Adet),
            KanatliSayisi = aktifHayvanlar.Sum(h => h.Adet) - tekler.Sum(h => h.Adet),
            TurDagilimi = tekler.GroupBy(h => h.HayvanTuru.Ad)
                .Select(g => new TurSayisi(g.Key, g.Sum(h => h.Adet)))
                .OrderByDescending(t => t.Adet).ThenBy(t => t.Tur)
                .ToList(),
            SonGunlerinSutu = gunler,
            BugunkuSut = gunler.LastOrDefault(g => g.Tarih == bugun.Date)?.Litre,
            OncekiSut = gunler.LastOrDefault(g => g.Tarih < bugun.Date),
            Uyarilar = okunmamisUyarilar,
            YaklasanAsi = asilar.Count,
            GecikenAsi = asilar.Count(a => a.KalanGun < 0)
        };
    }
}
