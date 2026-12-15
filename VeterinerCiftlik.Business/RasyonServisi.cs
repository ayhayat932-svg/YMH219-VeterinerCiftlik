using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Rasyon ve satırları (RasyonDetay) birlikte yönetilir: rasyon tek bir reçete gibi
/// başlığıyla ve satırlarıyla beraber kaydedilir (master-detail).
/// </summary>
public class RasyonServisi : BaseServis<Rasyon>
{
    /// <summary>Rasyonlar satırlarıyla ve satırlardaki yemlerle gelir (maliyet hesabı için).</summary>
    public override List<Rasyon> Listele()
    {
        using var isBirimi = new IsBirimi();
        List<Rasyon> rasyonlar = isBirimi.Repo<Rasyon>().Listele().OrderBy(r => r.Ad).ToList();
        var satirlar = isBirimi.Repo<RasyonDetay>().Listele(null, d => d.Yem).ToLookup(d => d.RasyonId);

        foreach (Rasyon rasyon in rasyonlar)
            rasyon.Detaylar = satirlar[rasyon.Id].ToList();

        return rasyonlar;
    }

    public List<RasyonDetay> SatirlariGetir(int rasyonId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<RasyonDetay>().Listele(d => d.RasyonId == rasyonId, d => d.Yem).ToList();
    }

    private protected override string SilinememeNedeni => "bu rasyon bir ya da daha fazla gruba atanmış.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Rasyon yeni, Rasyon? eski)
    {
        int id = yeni.Id;
        string ad = yeni.Ad;
        if (isBirimi.Repo<Rasyon>().VarMi(r => r.Ad == ad && r.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));

        if (yeni.Detaylar.Count == 0)
            throw new IsKuraliException("Rasyonda en az bir yem satırı olmalıdır.");

        var yemler = isBirimi.Repo<Yem>();
        foreach (RasyonDetay satir in yeni.Detaylar)
        {
            Yem yem = yemler.Getir(satir.YemId)
                ?? throw new IsKuraliException("Her satırda bir yem seçilmelidir.");

            if (satir.HayvanBasiGunlukKg <= 0)
                throw new IsKuraliException($"{yem.Ad} için hayvan başı günlük miktar girilmelidir.");
        }

        // GroupBy: aynı yemden birden fazla satır varsa yakalar.
        var tekrarlanan = yeni.Detaylar.GroupBy(d => d.YemId).FirstOrDefault(g => g.Count() > 1);
        if (tekrarlanan is not null)
            throw new IsKuraliException(
                $"{yemler.Getir(tekrarlanan.Key)!.Ad} rasyonda birden fazla kez var. Miktarları tek satırda birleştirin.");

        // Türe özel yemler tek bir türe ait olmalı: tavuk yemi ile at peleti aynı rasyonda olursa
        // bu rasyon hiçbir gruba atanamaz.
        var turler = yeni.Detaylar.Select(d => yemler.Getir(d.YemId)!).Where(y => y.HayvanTuruId is not null)
            .GroupBy(y => y.HayvanTuruId!.Value).ToList();
        if (turler.Count > 1)
            throw new IsKuraliException(
                $"Rasyonda farklı türlere özel yemler var ({string.Join(", ", turler.Select(t => t.First().Ad))}). " +
                "Bir rasyon tek bir türe ait özel yemler ve ortak yemlerden oluşmalı.");

        // Gruba atanmış rasyon, o grubun türüne uymayan yemle değiştirilemez.
        if (eski is not null)
        {
            foreach (Grup grup in isBirimi.Repo<Grup>().Bul(g => g.RasyonId == id))
                foreach (RasyonDetay satir in yeni.Detaylar)
                    YemServisi.TureUygunlukDenetle(isBirimi, yemler.Getir(satir.YemId)!, grup.HayvanTuruId,
                        $"bu rasyon \"{grup.Ad}\" grubuna atanmış, grup");
        }
    }

    /// <summary>
    /// Verilen türdeki bir gruba atanabilecek rasyonlar: bütün yemleri o türe uygun olanlar.
    /// Grup formundaki rasyon listesi bunu kullanır.
    /// </summary>
    public List<Rasyon> TureUygunlar(int hayvanTuruId) =>
        Listele().Where(r => r.Detaylar.All(d => d.Yem.TureUygunMu(hayvanTuruId))).ToList();

    /// <summary>Eski satırlar silinir, ekrandaki satırlar yeniden yazılır.</summary>
    private protected override void GuncellemedenOnce(IIsBirimi isBirimi, Rasyon yeni, Rasyon kayitli)
    {
        SatirlariSil(isBirimi, kayitli.Id);

        var satirRepo = isBirimi.Repo<RasyonDetay>();
        foreach (RasyonDetay satir in yeni.Detaylar)
            satirRepo.Ekle(new RasyonDetay { RasyonId = kayitli.Id, YemId = satir.YemId, HayvanBasiGunlukKg = satir.HayvanBasiGunlukKg });
    }

    private protected override void SilmedenOnce(IIsBirimi isBirimi, Rasyon rasyon) => SatirlariSil(isBirimi, rasyon.Id);

    private protected override void Aktar(Rasyon yeni, Rasyon kayitli)
    {
        kayitli.Ad = yeni.Ad;
        kayitli.Aciklama = yeni.Aciklama;
    }

    private static void SatirlariSil(IIsBirimi isBirimi, int rasyonId)
    {
        var satirRepo = isBirimi.Repo<RasyonDetay>();
        foreach (RasyonDetay satir in satirRepo.Bul(d => d.RasyonId == rasyonId))
            satirRepo.Sil(satir);
    }
}
