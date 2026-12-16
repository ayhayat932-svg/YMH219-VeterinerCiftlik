using System.Linq.Expressions;
using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

public class AsiKaydiServisi : BaseServis<AsiKaydi>
{
    /// <summary>Kaç gün kala bir doz "yaklaşıyor" sayılır.</summary>
    public const int YaklasmaGunu = 7;

    /// <summary>Aşı kayıtları, her biri için sonraki doz durumu hesaplanmış olarak gelir.</summary>
    public override List<AsiKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return DozlariHesapla(isBirimi.Repo<AsiKaydi>().Listele(null, a => a.Hayvan))
            .OrderByDescending(a => a.Tarih).ThenBy(a => a.Hayvan.KupeNo).ToList();
    }

    /// <summary>Bir hayvanın (ya da kümesin) aşı / ilaç kayıtları, sonraki doz durumuyla.</summary>
    public List<AsiKaydi> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return DozlariHesapla(isBirimi.Repo<AsiKaydi>().Listele(a => a.HayvanId == hayvanId, a => a.Hayvan))
            .OrderByDescending(a => a.Tarih).ToList();
    }

    private static List<AsiKaydi> DozlariHesapla(List<AsiKaydi> kayitlar)
    {
        // Aynı hayvana aynı aşının dozları sırayla değerlendirilir: sonraki doz yapıldıysa önceki kapanmıştır.
        foreach (var dozlar in kayitlar.GroupBy(a => (a.HayvanId, Asi: a.AsiAdi.ToUpperInvariant())))
        {
            List<AsiKaydi> sirali = dozlar.OrderBy(a => a.Tarih).ToList();
            for (int i = 0; i < sirali.Count; i++)
            {
                AsiKaydi doz = sirali[i];
                if (doz.SonrakiAsiTarihi is not DateTime sonraki)
                    continue; // Tek dozluk aşı: takip edilecek bir şey yok.

                if (i < sirali.Count - 1)
                {
                    doz.SonrakiDozDurumu = "Yapıldı";
                    continue;
                }

                doz.KalanGun = (sonraki.Date - DateTime.Today).Days;
                doz.SonrakiDozDurumu = doz.KalanGun switch
                {
                    < 0 => $"Gecikti ({-doz.KalanGun} gün)",
                    0 => "Bugün",
                    <= YaklasmaGunu => $"Yaklaşıyor ({doz.KalanGun} gün)",
                    _ => "Zamanı var"
                };
            }
        }

        return kayitlar;
    }

    /// <summary>
    /// Sonraki dozu gecikmiş ya da yaklaşmakta olan aşılar (sadece aktif hayvanlar).
    /// Liste ekranı ve ileride aşı gecikmesi uyarı kuralı bunu kullanır.
    /// </summary>
    public List<AsiKaydi> TakipGerekenler() =>
        Listele()
            .Where(a => a.Hayvan.Durum == HayvanDurumu.Aktif && a.KalanGun <= YaklasmaGunu)
            .OrderBy(a => a.KalanGun)
            .ToList();

    /// <summary>
    /// Daha önce girilmiş aşı / ilaç adları (formda otomatik tamamlama için). Kategori verilirse sadece o
    /// kategoride kullanılanlar gelir: kümes formunda sığır aşıları, sığır formunda kümes ilaçları önerilmez.
    /// </summary>
    public List<string> AsiAdlari(HayvanKategorisi? kategori = null)
    {
        using var isBirimi = new IsBirimi();
        Expression<Func<AsiKaydi, bool>>? filtre = null;
        if (kategori is HayvanKategorisi k)
            filtre = a => a.Hayvan.HayvanTuru.Kategori == k;
        return isBirimi.Repo<AsiKaydi>()
            .Listele(filtre)
            .Select(a => a.AsiAdi).Distinct(StringComparer.CurrentCultureIgnoreCase).Order().ToList();
    }

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(AsiKaydi kayit) => $"Bu hayvana o gün {kayit.AsiAdi} zaten girilmiş.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, AsiKaydi yeni, AsiKaydi? eski)
    {
        HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);

        if (yeni.SonrakiAsiTarihi is DateTime sonraki && sonraki.Date <= yeni.Tarih.Date)
            throw new IsKuraliException("Sonraki aşı tarihi, aşı tarihinden sonra olmalıdır.");

        int id = yeni.Id, hayvanId = yeni.HayvanId;
        string asi = yeni.AsiAdi;
        DateTime gun = yeni.Tarih.Date;
        if (isBirimi.Repo<AsiKaydi>().VarMi(a => a.HayvanId == hayvanId && a.AsiAdi == asi && a.Tarih.Date == gun && a.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    // Sıra önemli: sonraki tarih denetimi aşı tarihine göre yapıldığı için önce Tarih atanır.
    private protected override void Aktar(AsiKaydi yeni, AsiKaydi kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.AsiAdi = yeni.AsiAdi;
        kayitli.SonrakiAsiTarihi = null;
        kayitli.Tarih = yeni.Tarih;
        kayitli.SonrakiAsiTarihi = yeni.SonrakiAsiTarihi;
    }
}
