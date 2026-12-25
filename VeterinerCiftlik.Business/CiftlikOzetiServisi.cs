using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Ana sayfa özetinin kayıtlarını okur; hesabı <see cref="CiftlikOzeti"/> yapar.</summary>
public class CiftlikOzetiServisi
{
    public CiftlikOzeti Getir()
    {
        DateTime bugun = DateTime.Today;
        DateTime ilkGun = bugun.AddDays(-CiftlikOzeti.SutGunSayisi);

        using var isBirimi = new IsBirimi();
        List<Hayvan> hayvanlar = isBirimi.Repo<Hayvan>().Listele(h => h.Durum == HayvanDurumu.Aktif, h => h.HayvanTuru);
        List<SutKaydi> sutler = isBirimi.Repo<SutKaydi>().Listele(s => s.Tarih > ilkGun);
        // Hayvanın türü de okunur: uyarıya tıklanınca hangi kategorinin ekranı açılacağı bilinsin.
        List<Uyari> uyarilar = isBirimi.Repo<Uyari>()
            .Listele(u => !u.OkunduMu, u => u.Hayvan!.HayvanTuru, u => u.Padok)
            .OrderByDescending(u => u.OnemDerecesi).ThenByDescending(u => u.Tarih)
            .ToList();
        List<YaklasanAsi> asilar = new AsiProgramiServisi().YaklasanAsilar(bugun, AsiHatirlatmaServisi.KacGunOnce);

        return CiftlikOzeti.Hesapla(bugun, hayvanlar, sutler, uyarilar, asilar);
    }
}
