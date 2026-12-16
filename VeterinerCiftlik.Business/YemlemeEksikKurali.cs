using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// İçinde hayvan olan grubun yemlemesi girilmemişse ya da son yemleme günü rasyonun gerektirdiğinden azsa uyarır.
/// Yemleme grup bazında olduğu için uyarı hayvana değil gruba (ve padoğuna) aittir.
/// </summary>
public class YemlemeEksikKurali : UyariKurali
{
    public override UyariTuru Tur => UyariTuru.YemlemeEksik;

    public override string Aciklama =>
        $"Grubun {UyariEsikleri.YemlemeKayitsizGun} gündür yemleme kaydı yoksa ya da son yemleme rasyonun " +
        $"%{UyariEsikleri.YemlemeEnAzRasyonOrani * 100:0}'inden azsa uyarır.";

    internal override IEnumerable<Uyari> Denetle(UyariVerisi veri)
    {
        foreach (Grup grup in veri.Gruplar)
        {
            int hayvanSayisi = veri.Hayvanlar.Where(h => h.GrupId == grup.Id).Sum(h => h.Adet); // Sürüler adediyle.
            if (hayvanSayisi == 0)
                continue;

            List<YemlemeKaydi> kayitlar = veri.Yemlemeler[grup.Id].Where(y => y.Tarih.Date <= veri.Bugun).ToList();
            DateTime? sonGun = kayitlar.Count > 0 ? kayitlar.Max(y => y.Tarih.Date) : null;

            // Örn. eşik 2 ise: bugün ve dün kayıt yoksa uyar.
            if (sonGun is null || (veri.Bugun - sonGun.Value).Days >= UyariEsikleri.YemlemeKayitsizGun)
            {
                string son = sonGun is DateTime g ? $"son kayıt: {g:dd.MM.yyyy}" : "hiç kayıt yok";
                yield return GrupUyarisi(grup, OnemDerecesi.Yuksek,
                    $"\"{grup.Ad}\" grubu ({hayvanSayisi} hayvan): en az {UyariEsikleri.YemlemeKayitsizGun} gündür yemleme kaydı girilmedi ({son}).");
                continue;
            }

            // Son yemleme gününde verilen toplam, rasyonun gerektirdiği toplamla karşılaştırılır.
            if (grup.Rasyon is null || grup.Rasyon.Detaylar.Count == 0)
                continue;

            List<YemlemeKaydi> sonGunKayitlari = kayitlar.Where(y => y.Tarih.Date == sonGun.Value).ToList();
            decimal verilen = sonGunKayitlari.Sum(y => y.ToplamKg);
            decimal gereken = grup.Rasyon.Detaylar.Sum(d => d.HayvanBasiGunlukKg) * sonGunKayitlari.Max(y => y.HayvanSayisi);
            if (gereken == 0 || verilen >= gereken * UyariEsikleri.YemlemeEnAzRasyonOrani)
                continue;

            yield return GrupUyarisi(grup, OnemDerecesi.Orta,
                $"\"{grup.Ad}\" grubu: {sonGun:dd.MM.yyyy} tarihinde {verilen:n1} kg yem verildi, rasyona göre {gereken:n1} kg " +
                $"gerekiyordu (%{verilen / gereken * 100:n0}).");
        }
    }
}
