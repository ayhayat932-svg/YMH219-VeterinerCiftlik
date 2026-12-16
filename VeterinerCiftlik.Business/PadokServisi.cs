using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

public class PadokServisi : BaseServis<Padok>
{
    /// <summary>Padoklar, gruplarıyla ve gruplardaki hayvanlarla birlikte gelir (doluluk göstermek için).</summary>
    public override List<Padok> Listele()
    {
        using var isBirimi = new IsBirimi();
        List<Padok> padoklar = isBirimi.Repo<Padok>().Listele().OrderBy(p => p.Ad).ToList();

        // ToLookup: grupları PadokId'ye göre kümeler; her padok kendi gruplarını buradan alır.
        var padokGruplari = isBirimi.Repo<Grup>()
            .Listele(g => g.PadokId != null, g => g.Hayvanlar)
            .ToLookup(g => g.PadokId);

        foreach (Padok padok in padoklar)
            padok.Gruplar = padokGruplari[padok.Id].ToList();

        return padoklar;
    }

    private protected override string SilinememeNedeni => "bu padokta grup ya da padoğa ait uyarı kaydı var.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Padok yeni, Padok? eski)
    {
        int id = yeni.Id;
        string ad = yeni.Ad;
        if (isBirimi.Repo<Padok>().VarMi(p => p.Ad == ad && p.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));

        // Kapasite, içerideki hayvan sayısının altına düşürülemez.
        if (eski is not null)
            KapasiteyiDenetle(yeni, isBirimi.Repo<Hayvan>().Bul(h => h.Grup!.PadokId == id).Sum(h => h.Adet)); // Sürüler adediyle.
    }

    private protected override void Aktar(Padok yeni, Padok kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.Kapasite = yeni.Kapasite;
    }

    /// <summary>Hayvan ve grup servisleri de aynı kuralı kullanır.</summary>
    internal static void KapasiteyiDenetle(Padok padok, int hayvanSayisi)
    {
        if (hayvanSayisi > padok.Kapasite)
            throw new IsKuraliException(
                $"\"{padok.Ad}\" padoğunun kapasitesi yetersiz: kapasite {padok.Kapasite}, gereken {hayvanSayisi}.");
    }
}
