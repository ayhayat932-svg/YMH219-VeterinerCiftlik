using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

public class YemServisi : BaseServis<Yem>
{
    public override List<Yem> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Yem>().Listele(null, y => y.HayvanTuru).OrderBy(y => y.Ad).ToList();
    }

    /// <summary>Verilen türe verilebilecek yemler: o türe özel olanlar ve ortak (türü boş) yemler.</summary>
    public List<Yem> TureUygunlar(int hayvanTuruId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Yem>()
            .Listele(y => y.HayvanTuruId == null || y.HayvanTuruId == hayvanTuruId, y => y.HayvanTuru)
            .OrderBy(y => y.Ad)
            .ToList();
    }

    private protected override string SilinememeNedeni => "bu yem bir rasyonda ya da yemleme kaydında kullanılıyor.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Yem yeni, Yem? eski)
    {
        int id = yeni.Id;
        string ad = yeni.Ad;
        if (isBirimi.Repo<Yem>().VarMi(y => y.Ad == ad && y.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));

        if (yeni.HayvanTuruId is not int turId)
            return; // Ortak yem: her türe verilebilir, çelişki olamaz.

        HayvanTuru tur = isBirimi.Repo<HayvanTuru>().Getir(turId)
            ?? throw new IsKuraliException("Seçilen hayvan türü bulunamadı, silinmiş olabilir.");

        if (eski is null || eski.HayvanTuruId == turId)
            return;

        // Yem başka türden bir gruba verilmişse ya da o gruba atanmış bir rasyonda varsa türe özel yapılamaz.
        var gruplar = isBirimi.Repo<Grup>();
        var yemlenenGrupIdleri = isBirimi.Repo<YemlemeKaydi>().Bul(y => y.YemId == id).Select(y => y.GrupId).Distinct().ToList();
        var rasyonIdleri = isBirimi.Repo<RasyonDetay>().Bul(d => d.YemId == id).Select(d => d.RasyonId).Distinct().ToList();

        Grup? celisen = gruplar.Bul(g => g.HayvanTuruId != turId && (yemlenenGrupIdleri.Contains(g.Id) || (g.RasyonId != null && rasyonIdleri.Contains(g.RasyonId.Value))))
            .FirstOrDefault();
        if (celisen is not null)
            throw new IsKuraliException(
                $"{yeni.Ad} \"{celisen.Ad}\" grubunda (başka bir türde) kullanılıyor; sadece {tur.Ad} için yapılamaz.");
    }

    private protected override void Aktar(Yem yeni, Yem kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.Tur = yeni.Tur;
        kayitli.BirimFiyat = yeni.BirimFiyat;
        kayitli.Stok = yeni.Stok;
        kayitli.HayvanTuruId = yeni.HayvanTuruId;
    }

    /// <summary>Yem verilen türe uygun değilse anlaşılır mesajla hata fırlatır (yemleme ve rasyon kuralları kullanır).</summary>
    internal static void TureUygunlukDenetle(IIsBirimi isBirimi, Yem yem, int hayvanTuruId, string neyeVeriliyor)
    {
        if (yem.TureUygunMu(hayvanTuruId))
            return;

        string yemTuru = isBirimi.Repo<HayvanTuru>().Getir(yem.HayvanTuruId!.Value)?.Ad ?? "başka bir tür";
        string hedefTuru = isBirimi.Repo<HayvanTuru>().Getir(hayvanTuruId)?.Ad ?? "bu tür";
        throw new IsKuraliException($"{yem.Ad} sadece {yemTuru} içindir; {neyeVeriliyor} {hedefTuru} türünde.");
    }
}
