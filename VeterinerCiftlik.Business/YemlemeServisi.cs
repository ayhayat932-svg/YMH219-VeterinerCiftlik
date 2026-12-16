using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Gruba verilen yem. Kaydedilirken:
/// - o gün gruptaki hayvan sayısı grup geçmişinden bulunur (hayvan başı tüketim bununla hesaplanır),
/// - yem depodaki stoktan düşülür; kayıt silinir ya da değişirse stok geri düzeltilir.
/// </summary>
public class YemlemeServisi : BaseServis<YemlemeKaydi>
{
    public override List<YemlemeKaydi> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<YemlemeKaydi>()
            .Listele(null, y => y.Grup, y => y.Yem)
            .OrderByDescending(y => y.Tarih).ThenBy(y => y.Grup.Ad)
            .ToList();
    }

    /// <summary>Verilen tarihte grupta bulunan hayvan sayısı (o gün gruba giren sayılır, çıkan sayılmaz).</summary>
    public int HayvanSayisi(int grupId, DateTime tarih)
    {
        using var isBirimi = new IsBirimi();
        return GruptakiHayvanSayisi(isBirimi, grupId, tarih);
    }

    /// <summary>Grubun rasyonuna göre o gün bu yemden verilmesi gereken toplam miktar. Rasyonda yoksa null.</summary>
    public decimal? RasyonaGoreMiktar(int grupId, int yemId, DateTime tarih)
    {
        using var isBirimi = new IsBirimi();
        if (isBirimi.Repo<Grup>().Getir(grupId)?.RasyonId is not int rasyonId)
            return null;

        RasyonDetay? satir = isBirimi.Repo<RasyonDetay>().Bul(d => d.RasyonId == rasyonId && d.YemId == yemId).FirstOrDefault();
        return satir is null ? null : satir.HayvanBasiGunlukKg * GruptakiHayvanSayisi(isBirimi, grupId, tarih);
    }

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(YemlemeKaydi kayit) =>
        "Bu gruba o gün bu yem zaten girilmiş. Miktarı değiştirmek için mevcut kaydı düzenleyin.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, YemlemeKaydi yeni, YemlemeKaydi? eski)
    {
        Grup grup = isBirimi.Repo<Grup>().Getir(yeni.GrupId)
            ?? throw new IsKuraliException("Grup seçilmelidir.");
        Yem yem = isBirimi.Repo<Yem>().Getir(yeni.YemId)
            ?? throw new IsKuraliException("Yem seçilmelidir.");

        // Tavuk grubuna sığır yemi gibi türe uymayan yem verilemez.
        YemServisi.TureUygunlukDenetle(isBirimi, yem, grup.HayvanTuruId, $"\"{grup.Ad}\" grubu");

        int id = yeni.Id, grupId = yeni.GrupId, yemId = yeni.YemId;
        DateTime gun = yeni.Tarih.Date;
        if (isBirimi.Repo<YemlemeKaydi>().VarMi(y => y.GrupId == grupId && y.YemId == yemId && y.Tarih.Date == gun && y.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));

        // Hayvan sayısını kullanıcı girmez, kayıt anındaki grup geçmişinden hesaplanır.
        int sayi = GruptakiHayvanSayisi(isBirimi, grupId, gun);
        if (sayi == 0)
            throw new IsKuraliException($"{yeni.Tarih:dd.MM.yyyy} tarihinde \"{grup.Ad}\" grubunda hayvan yok.");
        yeni.HayvanSayisi = sayi;

        // Düzenlemede bu kaydın eski miktarı zaten stoktan düşülmüştü; önce o geri eklenmiş sayılır.
        decimal kullanilabilir = yem.Stok + (eski?.YemId == yemId ? eski.ToplamKg : 0);
        if (yeni.ToplamKg > kullanilabilir)
            throw new IsKuraliException($"Stok yetersiz: depoda {kullanilabilir:n2} kg {yem.Ad} var, {yeni.ToplamKg:n2} kg girildi.");
    }

    private protected override void EklemedenOnce(IIsBirimi isBirimi, YemlemeKaydi kayit) =>
        isBirimi.Repo<Yem>().Getir(kayit.YemId)!.Stok -= kayit.ToplamKg;

    private protected override void GuncellemedenOnce(IIsBirimi isBirimi, YemlemeKaydi yeni, YemlemeKaydi kayitli)
    {
        var yemler = isBirimi.Repo<Yem>();
        yemler.Getir(kayitli.YemId)!.Stok += kayitli.ToplamKg; // Eski miktarı depoya geri koy...
        yemler.Getir(yeni.YemId)!.Stok -= yeni.ToplamKg;       // ...yenisini düş.
    }

    private protected override void SilmedenOnce(IIsBirimi isBirimi, YemlemeKaydi kayit) =>
        isBirimi.Repo<Yem>().Getir(kayit.YemId)!.Stok += kayit.ToplamKg;

    private protected override void Aktar(YemlemeKaydi yeni, YemlemeKaydi kayitli)
    {
        kayitli.Tarih = yeni.Tarih;
        kayitli.GrupId = yeni.GrupId;
        kayitli.YemId = yeni.YemId;
        kayitli.ToplamKg = yeni.ToplamKg;
        kayitli.HayvanSayisi = yeni.HayvanSayisi;
    }

    /// <summary>
    /// Grup geçmişinde o tarihi kapsayan kayıtlar: giriş ≤ tarih ve (hâlâ grupta ya da çıkış > tarih).
    /// Kayıt sayısı değil adetler toplanır (sürü kaydı adedi kadar hayvan sayılır).
    /// Not: sürünün o günkü değil şu anki adedi kullanılır; adet geçmişi tutulmuyor.
    /// </summary>
    private static int GruptakiHayvanSayisi(IIsBirimi isBirimi, int grupId, DateTime tarih)
    {
        DateTime gun = tarih.Date;
        return isBirimi.Repo<GrupGecmisi>()
            .Listele(g => g.GrupId == grupId && g.GirisTarihi <= gun && (g.CikisTarihi == null || g.CikisTarihi > gun), g => g.Hayvan)
            .Sum(g => g.Hayvan.Adet);
    }
}
