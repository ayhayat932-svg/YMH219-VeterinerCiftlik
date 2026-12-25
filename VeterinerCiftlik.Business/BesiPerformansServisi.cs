using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Tartım ve yemleme kayıtlarından hayvan bazında besi performansını hesaplar:
/// günlük canlı ağırlık artışı ve yem dönüşüm oranı (YDO).
/// </summary>
public class BesiPerformansServisi
{
    /// <param name="grupId">Doluysa sadece dönem içinde bu grupta bulunmuş hayvanlar listelenir.</param>
    /// <param name="sadeceBesiGruplari">
    /// Grup seçilmemişse: true ise sadece şu an besi amaçlı bir grupta olan hayvanlar listelenir
    /// (sağmal inek, at gibi hayvanların kilo artışı besi performansı sayılmaz).
    /// </param>
    public List<BesiPerformansSatiri> Hesapla(DateTime baslangic, DateTime bitis, int? grupId = null, bool sadeceBesiGruplari = false)
    {
        baslangic = baslangic.Date;
        bitis = bitis.Date;
        if (bitis <= baslangic)
            throw new IsKuraliException("Bitiş tarihi, başlangıç tarihinden sonra olmalıdır.");

        // Hesap için gereken tüm kayıtlar bir kez okunur, gerisi bellekte yapılır.
        using var isBirimi = new IsBirimi();
        List<Hayvan> hayvanlar = isBirimi.Repo<Hayvan>().Listele(h => h.GirisTarihi <= bitis, h => h.HayvanTuru, h => h.Grup);
        if (grupId is null && sadeceBesiGruplari)
            hayvanlar = hayvanlar.Where(h => h.Grup?.Amac == GrupAmaci.Besi).ToList();
        ILookup<int, Tartim> tartimlar = isBirimi.Repo<Tartim>().Listele(t => t.Tarih <= bitis).ToLookup(t => t.HayvanId);
        // Alt sınır yok: ölçüm aralığı dönem başından önceki son tartımdan başlayabilir,
        // o aradaki yem de artışa katkı yaptığı için sayılmalıdır.
        List<YemlemeKaydi> yemlemeler = isBirimi.Repo<YemlemeKaydi>().Listele(y => y.Tarih < bitis, y => y.Yem);
        ILookup<int, GrupGecmisi> gecmisler = isBirimi.Repo<GrupGecmisi>().Listele().ToLookup(g => g.HayvanId);

        var satirlar = new List<BesiPerformansSatiri>();
        foreach (Hayvan hayvan in hayvanlar)
        {
            List<GrupGecmisi> gecmis = gecmisler[hayvan.Id].ToList();

            if (grupId is int secilen && !gecmis.Any(g => g.GrupId == secilen && KapsiyorMu(g, baslangic, bitis)))
                continue;

            // Ölçüm noktaları: çiftliğe giriş + tüm tartımlar, tarihe göre sıralı.
            var noktalar = tartimlar[hayvan.Id]
                .Select(t => (Tarih: t.Tarih.Date, t.Kilo))
                .Prepend((Tarih: hayvan.GirisTarihi.Date, Kilo: hayvan.GirisKilosu))
                .OrderBy(n => n.Tarih)
                .ToList();

            // Başlangıç: dönem başındaki son bilinen kilo (hayvan sonradan geldiyse giriş kilosu).
            var bas = noktalar.LastOrDefault(n => n.Tarih <= baslangic);
            if (bas == default)
                bas = noktalar[0];
            var son = noktalar.Last(n => n.Tarih <= bitis);

            if (son.Tarih <= bas.Tarih)
                continue; // Dönem içinde tartım yok, artış ölçülemez.

            // Hayvanın payına düşen yem: ölçüm aralığındaki, hayvanın o gün bulunduğu gruba yapılan yemlemeler.
            decimal yemKg = 0, maliyet = 0;
            foreach (YemlemeKaydi y in yemlemeler.Where(y => y.Tarih.Date >= bas.Tarih && y.Tarih.Date < son.Tarih))
            {
                if (!gecmis.Any(g => g.GrupId == y.GrupId && GruptaMi(g, y.Tarih.Date)))
                    continue;

                decimal pay = y.ToplamKg / y.HayvanSayisi;
                yemKg += pay;
                maliyet += pay * y.Yem.BirimFiyat;
            }

            satirlar.Add(new BesiPerformansSatiri
            {
                KupeNo = hayvan.KupeNo,
                Adet = hayvan.Adet,
                Tur = hayvan.HayvanTuru.Ad,
                Grup = hayvan.Grup?.Ad,
                Kategori = hayvan.HayvanTuru.Kategori,
                BesiGrubunda = hayvan.Grup?.Amac == GrupAmaci.Besi,
                BaslangicTarihi = bas.Tarih,
                BaslangicKilo = bas.Kilo,
                BitisTarihi = son.Tarih,
                BitisKilo = son.Kilo,
                TuketilenYemKg = yemKg,
                YemMaliyeti = maliyet
            });
        }

        return satirlar.OrderBy(s => s.KupeNo).ToList();
    }

    /// <summary>
    /// Sürünün yem dönüşüm oranı: satırların ortalaması değil, toplam yem / toplam artış.
    /// (Az yiyip az alan bir hayvan ile çok yiyip çok alan bir hayvan eşit ağırlıkta sayılmasın.)
    /// Sadece YDO'su hesaplanabilen hayvanlar katılır. Sürü satırları hayvan başı değer taşıdığı için
    /// adediyle çarpılır (500 tavukluk sürü tek bir sığırla aynı ağırlıkta sayılmasın).
    /// </summary>
    public static decimal? SuruYemDonusumOrani(IEnumerable<BesiPerformansSatiri> satirlar)
    {
        var hesaplananlar = satirlar.Where(s => s.YemDonusumOrani is not null).ToList();
        decimal toplamArtis = hesaplananlar.Sum(s => s.Artis * s.Adet);
        return toplamArtis > 0 ? hesaplananlar.Sum(s => s.TuketilenYemKg * s.Adet) / toplamArtis : null;
    }

    /// <summary>Hayvan o gün bu grupta mıydı? (Giriş günü sayılır, çıkış günü sayılmaz.)</summary>
    private static bool GruptaMi(GrupGecmisi g, DateTime gun) =>
        g.GirisTarihi.Date <= gun && (g.CikisTarihi is null || g.CikisTarihi.Value.Date > gun);

    /// <summary>Grup kaydı dönemle kesişiyor mu?</summary>
    private static bool KapsiyorMu(GrupGecmisi g, DateTime baslangic, DateTime bitis) =>
        g.GirisTarihi.Date <= bitis && (g.CikisTarihi is null || g.CikisTarihi.Value.Date > baslangic);
}
