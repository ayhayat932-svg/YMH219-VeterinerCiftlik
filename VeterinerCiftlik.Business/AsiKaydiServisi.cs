using System.Linq.Expressions;
using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

public class AsiKaydiServisi : BaseServis<AsiKaydi>
{
    public override List<AsiKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<AsiKaydi>().Listele(null, a => a.Hayvan)
            .OrderByDescending(a => a.Tarih).ThenBy(a => a.Hayvan.KupeNo).ToList();
    }

    /// <summary>Bir hayvanın (ya da kümesin) aşı / ilaç kayıtları, en yenisi üstte.</summary>
    public List<AsiKaydi> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<AsiKaydi>().Listele(a => a.HayvanId == hayvanId, a => a.Hayvan)
            .OrderByDescending(a => a.Tarih).ToList();
    }
    /// <summary>
    /// Daha önce girilmiş aşı / ilaç adları ve aşı programındaki aşılar (formda otomatik tamamlama için). Kategori verilirse sadece o
    /// kategoride kullanılanlar gelir: kümes formunda sığır aşıları, sığır formunda kümes ilaçları önerilmez.
    /// </summary>
    public List<string> AsiAdlari(HayvanKategorisi? kategori = null)
    {
        using var isBirimi = new IsBirimi();
        Expression<Func<AsiKaydi, bool>>? filtre = null;
        if (kategori is HayvanKategorisi k)
            filtre = a => a.Hayvan.HayvanTuru.Kategori == k;
        Expression<Func<AsiProgrami, bool>>? programFiltre = null;
        if (kategori is HayvanKategorisi pk)
            programFiltre = p => p.HayvanTuru.Kategori == pk;

        // Aşı programındaki adlar önce gelir: "şap" ile "Şap" gibi yazım farkında programdaki yazım önerilir.
        return isBirimi.Repo<AsiProgrami>().Listele(programFiltre).Select(p => p.AsiAdi)
            .Concat(isBirimi.Repo<AsiKaydi>().Listele(filtre).Select(a => a.AsiAdi))
            .Distinct(StringComparer.CurrentCultureIgnoreCase).Order().ToList();
    }

    /// <summary>Sağlık verisi: sadece veteriner hekim değiştirebilir, çiftçi görüntüler.</summary>
    private protected override bool VeterinerYetkisiGerekir => true;

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(AsiKaydi kayit) => $"Bu hayvana o gün {kayit.AsiAdi} zaten girilmiş.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, AsiKaydi yeni, AsiKaydi? eski)
    {
        HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);


        int id = yeni.Id, hayvanId = yeni.HayvanId;
        string asi = yeni.AsiAdi;
        DateTime gun = yeni.Tarih.Date;
        if (isBirimi.Repo<AsiKaydi>().VarMi(a => a.HayvanId == hayvanId && a.AsiAdi == asi && a.Tarih.Date == gun && a.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(AsiKaydi yeni, AsiKaydi kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.AsiAdi = yeni.AsiAdi;
        kayitli.Tarih = yeni.Tarih;
    }
}
