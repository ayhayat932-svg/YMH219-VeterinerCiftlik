using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Son tartım bir öncekinden (ilk tartımda giriş kilosundan) düşükse uyarır.</summary>
public class KiloKaybiKurali : UyariKurali
{
    public override UyariTuru Tur => UyariTuru.KiloKaybi;

    public override string Aciklama =>
        $"Son tartım bir öncekinden düşükse uyarır; %{UyariEsikleri.KiloKaybiYuksekOran * 100:0} ve üstü kayıp yüksek önemlidir.";

    internal override IEnumerable<Uyari> Denetle(UyariVerisi veri)
    {
        foreach (Hayvan hayvan in veri.Hayvanlar)
        {
            List<Tartim> tartimlar = veri.Tartimlar[hayvan.Id].OrderBy(t => t.Tarih).ToList();
            if (tartimlar.Count == 0)
                continue;

            Tartim son = tartimlar[^1];
            if ((veri.Bugun - son.Tarih.Date).Days > UyariEsikleri.TartimGuncellikGunu)
                continue; // Eski bilgi: bugünkü durumu göstermez.

            (DateTime tarih, decimal kilo) onceki = tartimlar.Count > 1
                ? (tartimlar[^2].Tarih, tartimlar[^2].Kilo)
                : (hayvan.GirisTarihi, hayvan.GirisKilosu);

            decimal kayip = onceki.kilo - son.Kilo;
            if (kayip <= 0)
                continue;

            decimal oran = kayip / onceki.kilo;
            yield return HayvanUyarisi(hayvan,
                oran >= UyariEsikleri.KiloKaybiYuksekOran ? OnemDerecesi.Yuksek : OnemDerecesi.Orta,
                $"{hayvan.KupeNo}: {onceki.tarih:dd.MM.yyyy} - {son.Tarih:dd.MM.yyyy} arasında {kayip:n1} kg kayıp " +
                $"({onceki.kilo:n1} → {son.Kilo:n1} kg, %{oran * 100:n1}).");
        }
    }
}
