using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Son tartım bir öncekinden düşükse uyarır. Hayvan üst üste birkaç tartımdır kilo kaybediyorsa
/// kayıp, düşüşün başladığı tartımdan itibaren toplam olarak hesaplanır
/// (310 → 290 → 284: sadece son 6 kg değil, toplam 26 kg).
/// </summary>
public class KiloKaybiKurali : UyariKurali
{
    public override UyariTuru Tur => UyariTuru.KiloKaybi;

    public override string Aciklama =>
        $"Son tartım bir öncekinden düşükse uyarır; üst üste kayıplar toplanır, %{UyariEsikleri.KiloKaybiYuksekOran * 100:0} ve üstü kayıp yüksek önemlidir.";

    internal override IEnumerable<Uyari> Denetle(UyariVerisi veri)
    {
        foreach (Hayvan hayvan in veri.Hayvanlar)
        {
            // Ölçüm noktaları: çiftliğe giriş + tartımlar, tarih sırasıyla.
            var noktalar = veri.Tartimlar[hayvan.Id]
                .Select(t => (Tarih: t.Tarih.Date, t.Kilo))
                .Prepend((Tarih: hayvan.GirisTarihi.Date, Kilo: hayvan.GirisKilosu))
                .OrderBy(n => n.Tarih)
                .ToList();

            if (noktalar.Count < 2)
                continue; // Hiç tartım yok.

            var son = noktalar[^1];
            if ((veri.Bugun - son.Tarih).Days > UyariEsikleri.TartimGuncellikGunu)
                continue; // Eski bilgi: bugünkü durumu göstermez.

            // Geriye doğru, kilo azalmaya devam ettiği sürece git: düşüşün başladığı nokta.
            int bas = noktalar.Count - 1;
            while (bas > 0 && noktalar[bas - 1].Kilo > noktalar[bas].Kilo)
                bas--;

            if (bas == noktalar.Count - 1)
                continue; // Son tartımda kayıp yok.

            var zirve = noktalar[bas];
            decimal kayip = zirve.Kilo - son.Kilo;
            decimal oran = kayip / zirve.Kilo;
            int tartimSayisi = noktalar.Count - 1 - bas;

            yield return HayvanUyarisi(hayvan,
                oran >= UyariEsikleri.KiloKaybiYuksekOran ? OnemDerecesi.Yuksek : OnemDerecesi.Orta,
                $"{hayvan.KupeNo}: {zirve.Tarih:dd.MM.yyyy} - {son.Tarih:dd.MM.yyyy} arasında {kayip:n1} kg kayıp " +
                $"({zirve.Kilo:n1} → {son.Kilo:n1} kg, %{oran * 100:n1}" +
                (tartimSayisi > 1 ? $", üst üste {tartimSayisi} tartımda düşüş)." : ")."));
        }
    }
}
