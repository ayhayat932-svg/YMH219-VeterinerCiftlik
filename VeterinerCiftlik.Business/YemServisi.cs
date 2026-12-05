using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

public class YemServisi : BaseServis<Yem>
{
    public override List<Yem> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Yem>().Listele().OrderBy(y => y.Ad).ToList();
    }

    private protected override string SilinememeNedeni => "bu yem bir rasyonda ya da yemleme kaydında kullanılıyor.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Yem yeni, Yem? eski)
    {
        int id = yeni.Id;
        string ad = yeni.Ad;
        if (isBirimi.Repo<Yem>().VarMi(y => y.Ad == ad && y.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(Yem yeni, Yem kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.Tur = yeni.Tur;
        kayitli.BirimFiyat = yeni.BirimFiyat;
        kayitli.Stok = yeni.Stok;
    }
}
