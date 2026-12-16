using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Programa göre bir hayvanın yapılması gereken aşısı.</summary>
/// <param name="SonYapilan">Bu aşının son yapıldığı tarih; hiç yapılmadıysa null (giriş tarihinden hesaplanır).</param>
/// <param name="KalanGun">Planlanan tarihe kalan gün; geçtiyse negatif.</param>
public record YaklasanAsi(Hayvan Hayvan, AsiProgrami Program, DateTime PlanlananTarih, DateTime? SonYapilan, int KalanGun);

/// <summary>
/// Aşı programı (tür + aşı + tekrar aralığı) kayıtları ve her hayvanın bir sonraki aşı tarihinin hesabı.
/// </summary>
public class AsiProgramiServisi : BaseServis<AsiProgrami>
{
    public override List<AsiProgrami> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<AsiProgrami>().Listele(null, p => p.HayvanTuru)
            .OrderBy(p => p.HayvanTuru.Ad).ThenBy(p => p.AsiAdi)
            .ToList();
    }

    /// <summary>
    /// Aktif hayvanların programdaki aşılarından, planlanan tarihine <paramref name="gunIcinde"/> gün ya da daha az
    /// kalanlar (tarihi geçmiş olanlar da). Planlanan tarih = aşının son yapıldığı gün (yoksa giriş tarihi) + tekrar aralığı.
    /// </summary>
    public List<YaklasanAsi> YaklasanAsilar(DateTime bugun, int gunIcinde)
    {
        using var isBirimi = new IsBirimi();
        List<AsiProgrami> programlar = isBirimi.Repo<AsiProgrami>().Listele(null, p => p.HayvanTuru);
        if (programlar.Count == 0)
            return [];

        var turunProgramlari = programlar.ToLookup(p => p.HayvanTuruId);
        List<Hayvan> hayvanlar = isBirimi.Repo<Hayvan>().Listele(h => h.Durum == HayvanDurumu.Aktif, h => h.HayvanTuru);
        var asilar = isBirimi.Repo<AsiKaydi>().Listele().ToLookup(a => a.HayvanId);

        var sonuc = new List<YaklasanAsi>();
        foreach (Hayvan hayvan in hayvanlar)
        {
            foreach (AsiProgrami program in turunProgramlari[hayvan.HayvanTuruId])
            {
                DateTime? son = asilar[hayvan.Id]
                    .Where(a => AyniAsiMi(a.AsiAdi, program.AsiAdi))
                    .Select(a => (DateTime?)a.Tarih.Date)
                    .Max();
                DateTime planlanan = (son ?? hayvan.GirisTarihi.Date).AddDays(program.TekrarGun);
                int kalan = (planlanan - bugun.Date).Days;
                if (kalan <= gunIcinde)
                    sonuc.Add(new YaklasanAsi(hayvan, program, planlanan, son, kalan));
            }
        }

        return sonuc.OrderBy(y => y.PlanlananTarih).ThenBy(y => y.Program.AsiAdi).ThenBy(y => y.Hayvan.KupeNo).ToList();
    }

    /// <summary>Aşı kaydındaki ad ile programdaki ad aynı aşı mı? (boşluk ve büyük / küçük harf fark etmez)</summary>
    internal static bool AyniAsiMi(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.CurrentCultureIgnoreCase);

    /// <summary>Sağlık verisi: sadece veteriner hekim değiştirebilir, çiftçi görüntüler.</summary>
    private protected override bool VeterinerYetkisiGerekir => true;

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(AsiProgrami kayit) => $"Bu türün programında \"{kayit.AsiAdi}\" zaten var.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, AsiProgrami yeni, AsiProgrami? eski)
    {
        if (isBirimi.Repo<HayvanTuru>().Getir(yeni.HayvanTuruId) is null)
            throw new IsKuraliException("Hayvan türü seçilmelidir.");

        int id = yeni.Id, turId = yeni.HayvanTuruId;
        if (isBirimi.Repo<AsiProgrami>().Bul(p => p.HayvanTuruId == turId && p.Id != id).Any(p => AyniAsiMi(p.AsiAdi, yeni.AsiAdi)))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(AsiProgrami yeni, AsiProgrami kayitli)
    {
        kayitli.HayvanTuruId = yeni.HayvanTuruId;
        kayitli.AsiAdi = yeni.AsiAdi;
        kayitli.TekrarGun = yeni.TekrarGun;
    }
}