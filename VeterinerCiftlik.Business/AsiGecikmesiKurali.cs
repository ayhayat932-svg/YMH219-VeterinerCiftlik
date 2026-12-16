using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Aktif hayvanın bekleyen aşı dozunun tarihi geçtiyse uyarır.</summary>
public class AsiGecikmesiKurali : UyariKurali
{
    public override UyariTuru Tur => UyariTuru.AsiGecikmesi;

    public override string Aciklama =>
        $"Sonraki doz tarihi geçen aşılar için uyarır; {UyariEsikleri.AsiGecikmesiYuksekGun} günden fazla gecikme yüksek önemlidir.";

    internal override IEnumerable<Uyari> Denetle(UyariVerisi veri)
    {
        var aktifler = veri.Hayvanlar.ToDictionary(h => h.Id);

        // KalanGun sadece her aşının son dozunda doludur; önceki dozlar "yapıldı" sayılır.
        foreach (AsiKaydi asi in veri.Asilar.Where(a => a.KalanGun < 0))
        {
            if (!aktifler.TryGetValue(asi.HayvanId, out Hayvan? hayvan))
                continue; // Satılmış / ölmüş hayvan.

            int gecikme = -asi.KalanGun!.Value;
            string ne = hayvan.HayvanTuru?.Kategori == HayvanKategorisi.Kanatli ? "ilacının" : "aşısının";
            yield return HayvanUyarisi(hayvan,
                gecikme > UyariEsikleri.AsiGecikmesiYuksekGun ? OnemDerecesi.Yuksek : OnemDerecesi.Orta,
                $"{hayvan.KupeNo}: {asi.AsiAdi} {ne} sonraki dozu {asi.SonrakiAsiTarihi:dd.MM.yyyy} tarihindeydi " +
                $"({gecikme} gün gecikti).");
        }
    }
}
