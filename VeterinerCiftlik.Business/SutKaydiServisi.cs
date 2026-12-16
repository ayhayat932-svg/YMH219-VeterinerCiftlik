using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Günlük süt verimi. Kayıt, o günü kapsayan laktasyona otomatik bağlanır;
/// süren bir laktasyon yoksa süt kaydı girilemez.
/// </summary>
public class SutKaydiServisi : BaseServis<SutKaydi>
{
    public override List<SutKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SutKaydi>()
            .Listele(null, s => s.Hayvan, s => s.Laktasyon)
            .OrderByDescending(s => s.Tarih).ThenBy(s => s.Hayvan.KupeNo)
            .ToList();
    }

    /// <summary>Süt kaydı girilebilen kategoriler: sadece büyükbaş ve küçükbaş (inek, koyun, keçi...).</summary>
    public static readonly HayvanKategorisi[] SutVerenKategoriler = [HayvanKategorisi.Buyukbas, HayvanKategorisi.Kucukbas];

    /// <summary>Bir hayvanın süt kayıtları (laktasyonuyla); süt ekranında küpe no seçilince.</summary>
    public List<SutKaydi> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SutKaydi>()
            .Listele(s => s.HayvanId == hayvanId, s => s.Hayvan, s => s.Laktasyon)
            .OrderByDescending(s => s.Tarih)
            .ToList();
    }

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(SutKaydi kayit) =>
        "Bu hayvanın o güne ait süt kaydı zaten var. Günün tüm sağımları tek kayda (günlük verim) girilir.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, SutKaydi yeni, SutKaydi? eski)
    {
        Hayvan hayvan = HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);
        LaktasyonServisi.SutVerebilirMiDenetle(isBirimi, hayvan);

        int id = yeni.Id, hayvanId = yeni.HayvanId;
        DateTime gun = yeni.Tarih.Date;

        // Kaydı, o günü kapsayan laktasyona bağla (kullanıcı laktasyon seçmez).
        Laktasyon laktasyon = isBirimi.Repo<Laktasyon>().Bul(l => l.HayvanId == hayvanId)
            .FirstOrDefault(l => l.TarihiKapsarMi(gun))
            ?? throw new IsKuraliException(
                $"{hayvan.KupeNo} için {gun:dd.MM.yyyy} tarihinde süren bir laktasyon yok. " +
                "Önce Laktasyonlar ekranından laktasyonu girin (ya da bitiş tarihini kontrol edin).");
        yeni.LaktasyonId = laktasyon.Id;

        if (isBirimi.Repo<SutKaydi>().VarMi(s => s.HayvanId == hayvanId && s.Tarih.Date == gun && s.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(SutKaydi yeni, SutKaydi kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.LaktasyonId = yeni.LaktasyonId;
        kayitli.Tarih = yeni.Tarih;
        kayitli.GunlukVerimLt = yeni.GunlukVerimLt;
    }
}
