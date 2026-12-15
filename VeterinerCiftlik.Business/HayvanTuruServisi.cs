using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

public class HayvanTuruServisi : BaseServis<HayvanTuru>
{
    public override List<HayvanTuru> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<HayvanTuru>().Listele().OrderBy(t => t.Ad).ToList();
    }

    private protected override string SilinememeNedeni => "bu türe ait hayvan, grup ya da türe özel yem var.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, HayvanTuru yeni, HayvanTuru? eski)
    {
        int id = yeni.Id;
        string ad = yeni.Ad;
        if (isBirimi.Repo<HayvanTuru>().VarMi(t => t.Ad == ad && t.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(HayvanTuru yeni, HayvanTuru kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.Kategori = yeni.Kategori;
    }
}
