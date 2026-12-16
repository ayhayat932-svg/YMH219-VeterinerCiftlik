using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

public class SutKaydiServisi : BaseServis<SutKaydi>
{
    public override List<SutKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SutKaydi>()
            .Listele(null, s => s.Hayvan)
            .OrderByDescending(s => s.Tarih).ThenBy(s => s.Hayvan.KupeNo)
            .ToList();
    }

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(SutKaydi kayit) =>
        "Bu hayvanın o güne ait süt kaydı zaten var. Sabah ve akşam sağımı aynı kayda girilir.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, SutKaydi yeni, SutKaydi? eski)
    {
        Hayvan hayvan = HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);

        if (isBirimi.Repo<HayvanTuru>().Getir(hayvan.HayvanTuruId)?.Kategori == HayvanKategorisi.Kanatli)
            throw new IsKuraliException($"{hayvan.KupeNo} kanatlı bir sürü; süt kaydı girilemez.");

        if (hayvan.Cinsiyet != Cinsiyet.Disi)
            throw new IsKuraliException($"{hayvan.KupeNo} dişi değil; süt kaydı sadece dişi hayvanlara girilir.");

        if (yeni.ToplamLt == 0)
            throw new IsKuraliException("Sabah ya da akşam sütünden en az biri girilmelidir.");

        int id = yeni.Id, hayvanId = yeni.HayvanId;
        DateTime gun = yeni.Tarih.Date;
        if (isBirimi.Repo<SutKaydi>().VarMi(s => s.HayvanId == hayvanId && s.Tarih.Date == gun && s.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(SutKaydi yeni, SutKaydi kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.Tarih = yeni.Tarih;
        kayitli.SabahLt = yeni.SabahLt;
        kayitli.AksamLt = yeni.AksamLt;
    }
}
