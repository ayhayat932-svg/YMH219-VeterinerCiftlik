using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

public class SaglikKaydiServisi : BaseServis<SaglikKaydi>
{
    public override List<SaglikKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SaglikKaydi>()
            .Listele(null, s => s.Hayvan)
            .OrderByDescending(s => s.Tarih).ThenBy(s => s.Hayvan.KupeNo)
            .ToList();
    }

    /// <summary>Bir hayvanın (ya da sürünün) sağlık kayıtları; sağlık ekranında küpe no / kümes / ad seçilince.</summary>
    public List<SaglikKaydi> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SaglikKaydi>()
            .Listele(s => s.HayvanId == hayvanId, s => s.Hayvan)
            .OrderByDescending(s => s.Tarih)
            .ToList();
    }

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    // Belirti zorunluluğu ve uzunluklar entity'de denetlenir; burada hayvan ve tarih kuralları.
    private protected override void KurallariDenetle(IIsBirimi isBirimi, SaglikKaydi yeni, SaglikKaydi? eski) =>
        HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);

    private protected override void Aktar(SaglikKaydi yeni, SaglikKaydi kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.Tarih = yeni.Tarih;
        kayitli.Belirti = yeni.Belirti;
        kayitli.Teshis = yeni.Teshis;
        kayitli.Tedavi = yeni.Tedavi;
        kayitli.Not = yeni.Not;
    }
}
