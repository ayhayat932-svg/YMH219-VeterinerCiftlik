using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Son günün sütü, önceki kayıtların ortalamasından belirgin düşükse uyarır (mastitis gibi sorunların erken işareti olabilir).
/// Sadece aynı laktasyonun kayıtları karşılaştırılır: yeni laktasyonun ilk günleri eski laktasyonun sonuyla kıyaslanmaz.
/// </summary>
public class SutDususuKurali : UyariKurali
{
    public override UyariTuru Tur => UyariTuru.SutDusus;

    public override string Aciklama =>
        $"Son süt, önceki {UyariEsikleri.SutKarsilastirmaKayit} kaydın ortalamasından %{UyariEsikleri.SutDususOrani * 100:0} ve üstü " +
        $"düşükse uyarır; %{UyariEsikleri.SutDususYuksekOran * 100:0} ve üstü yüksek önemlidir.";

    internal override IEnumerable<Uyari> Denetle(UyariVerisi veri)
    {
        foreach (Hayvan hayvan in veri.Hayvanlar)
        {
            List<SutKaydi> kayitlar = veri.SutKayitlari[hayvan.Id].OrderBy(s => s.Tarih).ToList();
            if (kayitlar.Count < UyariEsikleri.SutEnAzKayit + 1)
                continue; // Karşılaştırmak için yeterli geçmiş yok.

            SutKaydi son = kayitlar[^1];
            if ((veri.Bugun - son.Tarih.Date).Days > UyariEsikleri.SutGuncellikGunu)
                continue;

            kayitlar = kayitlar.Where(s => s.LaktasyonId == son.LaktasyonId).ToList();
            if (kayitlar.Count < UyariEsikleri.SutEnAzKayit + 1)
                continue; // Bu laktasyonda henüz yeterli kayıt yok.

            List<SutKaydi> onceki = kayitlar.SkipLast(1).TakeLast(UyariEsikleri.SutKarsilastirmaKayit).ToList();
            decimal ortalama = onceki.Average(s => s.GunlukVerimLt);
            if (ortalama == 0)
                continue;

            decimal dusus = (ortalama - son.GunlukVerimLt) / ortalama;
            if (dusus < UyariEsikleri.SutDususOrani)
                continue;

            yield return HayvanUyarisi(hayvan,
                dusus >= UyariEsikleri.SutDususYuksekOran ? OnemDerecesi.Yuksek : OnemDerecesi.Orta,
                $"{hayvan.KupeNo}: {son.Tarih:dd.MM.yyyy} süt {son.GunlukVerimLt:n1} lt; önceki {onceki.Count} kaydın ortalaması " +
                $"{ortalama:n1} lt (%{dusus * 100:n0} düşüş).");
        }
    }
}
