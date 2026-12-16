using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

public class GrupServisi : BaseServis<Grup>
{
    public override List<Grup> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Grup>()
            .Listele(null, g => g.HayvanTuru, g => g.Padok, g => g.Rasyon, g => g.Hayvanlar)
            .OrderBy(g => g.Ad)
            .ToList();
    }

    /// <summary>Bir hayvan kategorisindeki gruplar (grup ekranındaki kategori filtresi).</summary>
    public List<Grup> KategoriyeGoreListele(HayvanKategorisi kategori)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Grup>()
            .Listele(g => g.HayvanTuru.Kategori == kategori, g => g.HayvanTuru, g => g.Padok, g => g.Rasyon, g => g.Hayvanlar)
            .OrderBy(g => g.Ad)
            .ToList();
    }

    private protected override string AyniKayitMesaji(Grup grup) => $"\"{grup.Ad}\" amaçlı başka bir grup var.";

    /// <summary>Seçilen türe ait gruplar (sığır, koyun grubuna konulamaz).</summary>
    public List<Grup> TureGoreListele(int hayvanTuruId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Grup>().Listele(g => g.HayvanTuruId == hayvanTuruId).OrderBy(g => g.Ad).ToList();
    }

    private protected override string SilinememeNedeni =>
        "bu grupta hayvan var ya da gruba ait geçmiş, yemleme ya da sağlık kaydı bulunuyor.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Grup yeni, Grup? eski)
    {
        int id = yeni.Id;
        string ad = yeni.Ad;
        if (isBirimi.Repo<Grup>().VarMi(g => g.Ad == ad && g.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));

        if (isBirimi.Repo<HayvanTuru>().Getir(yeni.HayvanTuruId) is null)
            throw new IsKuraliException("Hayvan türü seçilmelidir.");

        // Sığır grubu, içinde sığır bulunmuşken koyun grubuna çevrilirse geçmiş kayıtlar anlamsızlaşır.
        if (eski is not null && eski.HayvanTuruId != yeni.HayvanTuruId
            && isBirimi.Repo<GrupGecmisi>().VarMi(g => g.GrupId == id))
            throw new IsKuraliException("Bu grupta hayvan bulunmuş, türü değiştirilemez. Yeni bir grup açın.");

        if (yeni.RasyonId is int rasyonId)
        {
            Rasyon rasyon = isBirimi.Repo<Rasyon>().Getir(rasyonId)
                ?? throw new IsKuraliException("Seçilen rasyon bulunamadı, silinmiş olabilir.");

            // Rasyondaki her yem grubun türüne uygun olmalı (tavuk grubuna at peleti içeren rasyon atanamaz).
            var yemler = isBirimi.Repo<Yem>();
            foreach (RasyonDetay satir in isBirimi.Repo<RasyonDetay>().Bul(d => d.RasyonId == rasyonId))
                YemServisi.TureUygunlukDenetle(isBirimi, yemler.Getir(satir.YemId)!, yeni.HayvanTuruId,
                    $"\"{rasyon.Ad}\" rasyonu \"{yeni.Ad}\" grubuna atanamaz, grup");
        }

        PadoguDenetle(isBirimi, yeni, eski);
    }

    /// <summary>Grup başka bir padoğa taşınıyorsa oradaki hayvanlarla birlikte sığmalı.</summary>
    private static void PadoguDenetle(IIsBirimi isBirimi, Grup yeni, Grup? eski)
    {
        if (yeni.PadokId is not int padokId || padokId == eski?.PadokId)
            return;

        Padok padok = isBirimi.Repo<Padok>().Getir(padokId)
            ?? throw new IsKuraliException("Seçilen padok bulunamadı, silinmiş olabilir.");

        int id = yeni.Id;
        PadokServisi.KapasiteyiDenetle(padok,
            isBirimi.Repo<Hayvan>().Bul(h => h.GrupId == id || h.Grup!.PadokId == padokId).Sum(h => h.Adet)); // Sürüler adediyle.
    }

    private protected override void Aktar(Grup yeni, Grup kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.HayvanTuruId = yeni.HayvanTuruId;
        kayitli.Amac = yeni.Amac;
        kayitli.PadokId = yeni.PadokId;
        kayitli.RasyonId = yeni.RasyonId;
    }
}
