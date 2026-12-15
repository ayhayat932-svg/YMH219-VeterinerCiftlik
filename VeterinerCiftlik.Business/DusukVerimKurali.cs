using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Besi grubundaki hayvan kilo alıyor ama beklenenden yavaş alıyorsa uyarır.
/// (Kilo kaybı ayrı kuralın işidir; burada sadece düşük ama pozitif artış aranır.)
/// </summary>
public class DusukVerimKurali : UyariKurali
{
    public override UyariTuru Tur => UyariTuru.DusukVerim;

    public override string Aciklama =>
        $"Besideki hayvanın günlük artışı eşiğin altındaysa uyarır (büyükbaş {UyariEsikleri.BuyukbasEnDusukGunlukArtis} kg/gün, " +
        $"küçükbaş {UyariEsikleri.KucukbasEnDusukGunlukArtis} kg/gün, kanatlı {UyariEsikleri.KanatliEnDusukGunlukArtis} kg/gün; at için denetlenmez).";

    internal override IEnumerable<Uyari> Denetle(UyariVerisi veri)
    {
        foreach (Hayvan hayvan in veri.Hayvanlar.Where(h => h.Grup?.Amac == GrupAmaci.Besi))
        {
            List<Tartim> tartimlar = veri.Tartimlar[hayvan.Id].OrderBy(t => t.Tarih).ToList();
            if (tartimlar.Count == 0)
                continue;

            Tartim son = tartimlar[^1];
            if ((veri.Bugun - son.Tarih.Date).Days > UyariEsikleri.TartimGuncellikGunu)
                continue;

            (DateTime tarih, decimal kilo) onceki = tartimlar.Count > 1
                ? (tartimlar[^2].Tarih, tartimlar[^2].Kilo)
                : (hayvan.GirisTarihi, hayvan.GirisKilosu);

            int gun = (son.Tarih.Date - onceki.tarih.Date).Days;
            if (gun < UyariEsikleri.VerimEnAzGun)
                continue; // Çok kısa aralıkta tartım hatası sonucu çok etkiler.

            // Eşik kategoriye göre (büyükbaş, küçükbaş, kanatlı); tek tırnaklılarda verim denetlenmez.
            if (UyariEsikleri.EnDusukGunlukArtis(hayvan.HayvanTuru.Kategori) is not decimal esik)
                continue;

            decimal gunlukArtis = (son.Kilo - onceki.kilo) / gun;
            if (gunlukArtis < 0 || gunlukArtis >= esik)
                continue;

            yield return HayvanUyarisi(hayvan, OnemDerecesi.Orta,
                $"{hayvan.KupeNo}: son {gun} günde günlük artış {gunlukArtis:n3} kg/gün, beklenen en az {esik:n3} kg/gün " +
                $"({onceki.kilo:n2} → {son.Kilo:n2} kg, son tartım {son.Tarih:dd.MM.yyyy}).");
        }
    }
}
