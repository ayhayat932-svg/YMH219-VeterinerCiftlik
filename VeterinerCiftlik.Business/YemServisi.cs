using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

public class YemServisi : BaseServis<Yem>
{
    public override List<Yem> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Yem>().Listele().OrderBy(y => y.Ad).ToList();
    }

    /// <summary>Verilen kategorideki hayvanlara verilebilecek yemler: o kategoriye özel olanlar ve ortak yemler.</summary>
    public List<Yem> KategoriyeUygunlar(HayvanKategorisi kategori)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Yem>()
            .Listele(y => y.Kategori == null || y.Kategori == kategori)
            .OrderBy(y => y.Ad)
            .ToList();
    }

    /// <summary>Verilen türdeki (ör. grubun türü) hayvanlara verilebilecek yemler; türün kategorisine bakılır.</summary>
    public List<Yem> TureUygunlar(int hayvanTuruId)
    {
        using var isBirimi = new IsBirimi();
        HayvanKategorisi kategori = TurunKategorisi(isBirimi, hayvanTuruId);
        return isBirimi.Repo<Yem>()
            .Listele(y => y.Kategori == null || y.Kategori == kategori)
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

        if (yeni.Kategori is not HayvanKategorisi kategori)
            return; // Ortak yem: her hayvana verilebilir, çelişki olamaz.

        if (!Enum.IsDefined(kategori))
            throw new IsKuraliException("Geçersiz hayvan kategorisi.");

        if (eski is null || eski.Kategori == kategori)
            return;

        // Yem başka kategoriden bir gruba verilmişse ya da öyle bir gruba atanmış rasyonda varsa o kategoriye özel yapılamaz.
        var yemlenenGrupIdleri = isBirimi.Repo<YemlemeKaydi>().Bul(y => y.YemId == id).Select(y => y.GrupId).Distinct().ToList();
        var rasyonIdleri = isBirimi.Repo<RasyonDetay>().Bul(d => d.YemId == id).Select(d => d.RasyonId).Distinct().ToList();

        Grup? celisen = isBirimi.Repo<Grup>()
            .Listele(g => g.HayvanTuru.Kategori != kategori
                && (yemlenenGrupIdleri.Contains(g.Id) || (g.RasyonId != null && rasyonIdleri.Contains(g.RasyonId.Value))),
                g => g.HayvanTuru)
            .FirstOrDefault();
        if (celisen is not null)
            throw new IsKuraliException(
                $"{yeni.Ad} \"{celisen.Ad}\" grubunda ({celisen.HayvanTuru.Ad}, {celisen.HayvanTuru.Kategori.GorunenAd()}) kullanılıyor; " +
                $"sadece {kategori.GorunenAd()} hayvanlara özel yapılamaz.");
    }

    private protected override void Aktar(Yem yeni, Yem kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.Tur = yeni.Tur;
        kayitli.BirimFiyat = yeni.BirimFiyat;
        kayitli.Stok = yeni.Stok;
        kayitli.Kategori = yeni.Kategori;
    }

    internal static HayvanKategorisi TurunKategorisi(IIsBirimi isBirimi, int hayvanTuruId) =>
        (isBirimi.Repo<HayvanTuru>().Getir(hayvanTuruId)
            ?? throw new IsKuraliException("Hayvan türü bulunamadı, silinmiş olabilir.")).Kategori;

    /// <summary>
    /// Yem verilen türdeki hayvanlara uygun değilse anlaşılır mesajla hata fırlatır
    /// (yemleme, grup ve rasyon kuralları kullanır). Karar türün kategorisine göre verilir.
    /// </summary>
    internal static void TureUygunlukDenetle(IIsBirimi isBirimi, Yem yem, int hayvanTuruId, string neyeVeriliyor)
    {
        HayvanTuru tur = isBirimi.Repo<HayvanTuru>().Getir(hayvanTuruId)
            ?? throw new IsKuraliException("Hayvan türü bulunamadı, silinmiş olabilir.");
        if (yem.KategoriyeUygunMu(tur.Kategori))
            return;

        throw new IsKuraliException(
            $"{yem.Ad} sadece {yem.KategoriAdi} hayvanlar içindir; {neyeVeriliyor} {tur.Ad} ({tur.Kategori.GorunenAd()}).");
    }
}
