using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

public class SaglikKaydiServisi : BaseServis<SaglikKaydi>
{
    public override List<SaglikKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SaglikKaydi>()
            .Listele(null, s => s.Hayvan, s => s.Grup!)
            .OrderByDescending(s => s.Tarih).ThenBy(s => s.Hayvan.KupeNo)
            .ToList();
    }

    /// <summary>Bir hayvanın (ya da sürünün) sağlık kayıtları; sağlık ekranında küpe no / kümes / ad seçilince.</summary>
    public List<SaglikKaydi> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SaglikKaydi>()
            .Listele(s => s.HayvanId == hayvanId, s => s.Hayvan, s => s.Grup!)
            .OrderByDescending(s => s.Tarih)
            .ToList();
    }

    /// <summary>
    /// Hayvanın verilen gün hangi grupta olduğu (grup geçmişinden). Formda öneri olarak kullanılır;
    /// o gün bir grupta değilse null.
    /// </summary>
    public int? TarihtekiGrupId(int hayvanId, DateTime tarih)
    {
        using var isBirimi = new IsBirimi();
        DateTime gun = tarih.Date;
        return isBirimi.Repo<GrupGecmisi>()
            .Bul(g => g.HayvanId == hayvanId && g.GirisTarihi.Date <= gun && (g.CikisTarihi == null || g.CikisTarihi.Value.Date >= gun))
            .OrderByDescending(g => g.GirisTarihi)
            .Select(g => (int?)g.GrupId)
            .FirstOrDefault();
    }

    /// <summary>Sağlık verisi: sadece veteriner hekim değiştirebilir, çiftçi görüntüler.</summary>
    private protected override bool VeterinerYetkisiGerekir => true;

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    // Teşhis zorunluluğu ve uzunluklar entity'de denetlenir; burada hayvan, tarih ve grup kuralları.
    private protected override void KurallariDenetle(IIsBirimi isBirimi, SaglikKaydi yeni, SaglikKaydi? eski)
    {
        Hayvan hayvan = HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);

        if (yeni.GrupId is int grupId)
        {
            Grup grup = isBirimi.Repo<Grup>().Getir(grupId)
                ?? throw new IsKuraliException("Seçilen grup bulunamadı, silinmiş olabilir.");
            if (grup.HayvanTuruId != hayvan.HayvanTuruId)
                throw new IsKuraliException($"{grup.Ad} grubu {hayvan.KupeNo} ile aynı türden hayvanların grubu değil.");
        }
    }

    private protected override void Aktar(SaglikKaydi yeni, SaglikKaydi kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.GrupId = yeni.GrupId;
        kayitli.Tarih = yeni.Tarih;
        kayitli.Teshis = yeni.Teshis;
        kayitli.Tedavi = yeni.Tedavi;
        kayitli.Not = yeni.Not;
    }
}
