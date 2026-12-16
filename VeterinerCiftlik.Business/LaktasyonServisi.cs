using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Laktasyon kayıtları ve kuralları: numara benzersiz, tarihler çakışmaz ve numara sırasıyla ilerler,
/// kuru dönem sadece biten laktasyona girilir ve sonraki doğumu geçmez.
/// </summary>
public class LaktasyonServisi : BaseServis<Laktasyon>
{
    public override List<Laktasyon> Listele()
    {
        using var isBirimi = new IsBirimi();
        return VerimleriHesapla(isBirimi.Repo<Laktasyon>().Listele(null, l => l.Hayvan, l => l.SutKayitlari))
            .OrderBy(l => l.Hayvan.KupeNo).ThenByDescending(l => l.No)
            .ToList();
    }

    /// <summary>Bir hayvanın laktasyonları (en yenisi üstte), ortalama günlük verim ve toplam sütle.</summary>
    public List<Laktasyon> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return VerimleriHesapla(isBirimi.Repo<Laktasyon>().Listele(l => l.HayvanId == hayvanId, l => l.SutKayitlari))
            .OrderByDescending(l => l.No)
            .ToList();
    }

    /// <summary>Yeni laktasyon formunda önerilecek numara: hayvanın son laktasyonundan bir fazlası.</summary>
    public int SiradakiNo(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Laktasyon>().Bul(l => l.HayvanId == hayvanId).Select(l => l.No).DefaultIfEmpty(0).Max() + 1;
    }

    private static List<Laktasyon> VerimleriHesapla(List<Laktasyon> laktasyonlar)
    {
        foreach (Laktasyon l in laktasyonlar)
        {
            l.ToplamSut = l.SutKayitlari.Sum(s => s.GunlukVerimLt);
            l.OrtalamaGunlukVerim = l.SutKayitlari.Count > 0 ? l.SutKayitlari.Average(s => s.GunlukVerimLt) : null;
        }
        return laktasyonlar;
    }

    private protected override string SilinememeNedeni => "bu laktasyona ait süt kayıtları var; önce onları silin.";

    private protected override string AyniKayitMesaji(Laktasyon laktasyon) => $"Bu hayvanın {laktasyon.No}. laktasyonu zaten var.";

    /// <summary>
    /// Süt sadece büyükbaş ve küçükbaş dişilerden alınır. Laktasyon ve süt kaydı servisleri ortak kullanır.
    /// </summary>
    internal static void SutVerebilirMiDenetle(IIsBirimi isBirimi, Hayvan hayvan)
    {
        if (isBirimi.Repo<HayvanTuru>().Getir(hayvan.HayvanTuruId)?.Kategori is HayvanKategorisi kategori
            && !SutKaydiServisi.SutVerenKategoriler.Contains(kategori))
            throw new IsKuraliException(
                $"{hayvan.KupeNo} {kategori.GorunenAd().ToLower()} kategorisinde; süt ve laktasyon sadece büyükbaş ve küçükbaş hayvanlara girilir.");

        if (hayvan.Cinsiyet != Cinsiyet.Disi)
            throw new IsKuraliException($"{hayvan.KupeNo} dişi değil; süt ve laktasyon sadece dişi hayvanlara girilir.");
    }

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Laktasyon yeni, Laktasyon? eski)
    {
        Hayvan hayvan = isBirimi.Repo<Hayvan>().Getir(yeni.HayvanId)
            ?? throw new IsKuraliException("Hayvan seçilmelidir.");
        if (yeni.HayvanId != eski?.HayvanId && hayvan.Durum != HayvanDurumu.Aktif)
            throw new IsKuraliException($"{hayvan.KupeNo} aktif değil (satılmış ya da ölmüş), yeni laktasyon girilemez.");
        SutVerebilirMiDenetle(isBirimi, hayvan);

        if (yeni.Bitis < yeni.Baslangic)
            throw new IsKuraliException("Laktasyon bitişi, başlangıcından önce olamaz.");

        if (yeni.KuruDonemGun is not null && yeni.Bitis is null)
            throw new IsKuraliException("Kuru dönem, laktasyon bittikten sonra başlar; önce laktasyon bitişini girin.");

        int id = yeni.Id, hayvanId = yeni.HayvanId, no = yeni.No;
        if (isBirimi.Repo<Laktasyon>().VarMi(l => l.HayvanId == hayvanId && l.No == no && l.Id != id))
            throw new IsKuraliException($"{hayvan.KupeNo} için {no}. laktasyon zaten var.");

        List<Laktasyon> digerleri = isBirimi.Repo<Laktasyon>().Bul(l => l.HayvanId == hayvanId && l.Id != id);
        foreach (Laktasyon diger in digerleri)
        {
            // İki dönem çakışıyor mu? (Bitişi boş olan, bugüne kadar sürüyor demektir.)
            bool cakisiyor = diger.Baslangic <= (yeni.Bitis ?? DateTime.MaxValue) && yeni.Baslangic <= (diger.Bitis ?? DateTime.MaxValue);
            if (cakisiyor)
                throw new IsKuraliException(diger.DevamEdiyor && diger.Baslangic < yeni.Baslangic
                    ? $"{hayvan.KupeNo} için {diger.No}. laktasyon hâlâ devam ediyor; önce onun bitiş tarihini girin."
                    : $"Tarihler {diger.No}. laktasyonla ({Aralik(diger)}) çakışıyor.");

            if ((diger.No < yeni.No) != (diger.Baslangic < yeni.Baslangic))
                throw new IsKuraliException(
                    $"Laktasyon numarası tarihlerle uyumsuz: {diger.No}. laktasyon {diger.Baslangic:dd.MM.yyyy} tarihinde başlıyor.");
        }

        // Kuru dönem bir sonraki doğumda (sonraki laktasyonun başlangıcı) biter; onu geçemez.
        Laktasyon? sonraki = digerleri.Where(l => l.Baslangic > yeni.Baslangic).MinBy(l => l.Baslangic);
        if (sonraki is not null && yeni.Bitis is DateTime bitis && yeni.KuruDonemGun is int kuru
            && bitis.AddDays(kuru) > sonraki.Baslangic)
            throw new IsKuraliException(
                $"Kuru dönem, {sonraki.No}. laktasyonun başlangıcını ({sonraki.Baslangic:dd.MM.yyyy}) geçemez; " +
                $"en fazla {(sonraki.Baslangic - bitis).Days} gün olabilir.");

        if (eski is not null)
        {
            // Tarihler daraltılırsa bu laktasyona bağlı süt kayıtları dışarıda kalmasın.
            List<SutKaydi> disarida = isBirimi.Repo<SutKaydi>().Bul(s => s.LaktasyonId == id)
                .Where(s => !yeni.TarihiKapsarMi(s.Tarih)).OrderBy(s => s.Tarih).ToList();
            if (disarida.Count > 0)
                throw new IsKuraliException(
                    $"Bu laktasyona ait {disarida.Count} süt kaydı yeni tarih aralığının dışında kalıyor " +
                    $"({disarida[0].Tarih:dd.MM.yyyy} - {disarida[^1].Tarih:dd.MM.yyyy}). Önce o kayıtları düzeltin.");
        }
    }

    private static string Aralik(Laktasyon l) =>
        $"{l.Baslangic:dd.MM.yyyy} - {(l.Bitis is DateTime b ? b.ToString("dd.MM.yyyy") : "devam ediyor")}";

    private protected override void Aktar(Laktasyon yeni, Laktasyon kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.No = yeni.No;
        kayitli.Baslangic = yeni.Baslangic;
        kayitli.Bitis = yeni.Bitis;
        kayitli.KuruDonemGun = yeni.KuruDonemGun;
    }
}
