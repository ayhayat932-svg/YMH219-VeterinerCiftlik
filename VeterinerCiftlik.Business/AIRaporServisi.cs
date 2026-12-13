using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Yapay zekanın yazdığı raporlar (AIRaporlari tablosu):
/// - Genel: sürünün haftalık özeti. Açılışta son genel rapordan bu yana 7 gün geçtiyse kendiliğinden üretilir.
/// - Hayvan: tek bir hayvanın değerlendirmesi, kullanıcı istediğinde.
/// </summary>
public class AIRaporServisi
{
    /// <summary>Genel raporun kaç günde bir kendiliğinden üretileceği.</summary>
    public const int RaporAraligiGun = 7;

    private readonly IYapayZekaServisi _yapayZeka;

    public AIRaporServisi() : this(YapayZekaFabrikasi.Olustur()) { }

    public AIRaporServisi(IYapayZekaServisi yapayZeka)
    {
        _yapayZeka = yapayZeka;
    }

    public bool YapayZekaHazir => _yapayZeka.Hazir;

    public string SaglayiciAdi => _yapayZeka.Ad;

    public List<AIRapor> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<AIRapor>().Listele(null, r => r.Hayvan).OrderByDescending(r => r.Tarih).ToList();
    }

    /// <summary>Hiç genel rapor yoksa ya da sonuncusu RaporAraligiGun günden eskiyse true.</summary>
    public bool GenelRaporGerekli()
    {
        using var isBirimi = new IsBirimi();
        DateTime? son = isBirimi.Repo<AIRapor>().Listele(r => r.Tur == RaporTuru.Genel).Select(r => (DateTime?)r.Tarih).Max();
        return son is null || (DateTime.Today - son.Value.Date).Days >= RaporAraligiGun;
    }

    public async Task<AIRapor> GenelRaporOlusturAsync(CancellationToken iptal = default)
    {
        const string istek = """
            Sürünün son haftasını değerlendiren bir rapor yaz. Bölümler (başlıkları BÜYÜK HARFLE yaz):
            GENEL DURUM: Sürünün kısa özeti (hayvan sayıları, gruplar).
            BESİ PERFORMANSI: Ortalama günlük artış ve yem dönüşüm oranı; en iyi ve en kötü giden hayvanlar ve olası nedenleri.
            SAĞLIK VE AŞI: Sağlık kayıtları, geciken / yaklaşan aşılar.
            YEMLEME VE STOK: Yemleme düzeni, eksik kayıtlar, yemin kaç gün yeteceği.
            ÖNCELİKLİ YAPILACAKLAR: Önem sırasına göre 3-6 madde.
            Verilerde olmayan konuda "kayıt yok" de, tahmin yürütme. Kesin teşhis koyma.
            """;
        string icerik = await _yapayZeka.SorAsync(AsistanServisi.SistemTalimati(CiftlikBaglami.Olustur()), [new KonusmaMesaji(true, istek)], iptal);
        return Kaydet(new AIRapor { Tur = RaporTuru.Genel, Icerik = icerik, Tarih = DateTime.Now });
    }

    public async Task<AIRapor> HayvanRaporuOlusturAsync(int hayvanId, CancellationToken iptal = default)
    {
        Hayvan hayvan;
        using (var isBirimi = new IsBirimi())
        {
            hayvan = isBirimi.Repo<Hayvan>().Getir(hayvanId)
                ?? throw new IsKuraliException("Hayvan bulunamadı, silinmiş olabilir.");
        }

        string istek = $"""
            {hayvan.KupeNo} küpe numaralı hayvan için bir değerlendirme raporu yaz. Bölümler (başlıkları BÜYÜK HARFLE yaz):
            GENEL BİLGİ, BÜYÜME VE BESİ PERFORMANSI (grubun ortalamasıyla karşılaştır), SAĞLIK VE AŞI, ÖNERİLER.
            Verilerde olmayan konuda "kayıt yok" de. Kesin teşhis koyma.
            """;
        // Soruda küpe numarası geçtiği için bağlama hayvanın ayrıntılı geçmişi eklenir.
        string icerik = await _yapayZeka.SorAsync(AsistanServisi.SistemTalimati(CiftlikBaglami.Olustur(istek)), [new KonusmaMesaji(true, istek)], iptal);
        return Kaydet(new AIRapor { Tur = RaporTuru.Hayvan, HayvanId = hayvanId, Icerik = icerik, Tarih = DateTime.Now });
    }

    public void Sil(int id)
    {
        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<AIRapor>();
        if (repo.Getir(id) is AIRapor rapor)
        {
            repo.Sil(rapor);
            isBirimi.Kaydet();
        }
    }

    private static AIRapor Kaydet(AIRapor rapor)
    {
        using var isBirimi = new IsBirimi();
        isBirimi.Repo<AIRapor>().Ekle(rapor);
        isBirimi.Kaydet();
        return rapor;
    }
}
