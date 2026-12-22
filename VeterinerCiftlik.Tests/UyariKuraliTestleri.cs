using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;
using static VeterinerCiftlik.Tests.VeriYardimcisi;

namespace VeterinerCiftlik.Tests;

public class KiloKaybiKuraliTestleri
{
    private readonly KiloKaybiKurali _kural = new();

    [Fact]
    public void UstUsteKayiplarToplanir()
    {
        // 310 → 290 → 284: son 6 kg değil, toplam 26 kg kayıp.
        Uyari uyari = Assert.Single(Calistir(_kural, Hayvan(), [Tartim(40, 310), Tartim(20, 290), Tartim(2, 284)]));

        Assert.Equal(UyariTuru.KiloKaybi, uyari.Tur);
        Assert.Contains($"{26m:n2} kg kayıp", uyari.Mesaj);
        Assert.Contains("üst üste 2 tartımda", uyari.Mesaj);
    }

    [Fact]
    public void KiloArtiyorsaUyarmaz() =>
        Assert.Empty(Calistir(_kural, Hayvan(), [Tartim(20, 310), Tartim(2, 330)]));

    [Fact]
    public void HicTartimYoksaUyarmaz() => Assert.Empty(Calistir(_kural, Hayvan()));

    [Fact]
    public void TekTartimGirisKilosuylaKarsilastirilir() =>
        Assert.Single(Calistir(_kural, Hayvan(girisKilosu: 300), [Tartim(2, 295)]));

    [Theory]
    [InlineData(30, 1)] // Sınır: 30 günlük tartım hâlâ günceldir.
    [InlineData(31, 0)]
    public void EskiTartimDikkateAlinmaz(int gunOnce, int beklenenUyari) =>
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(), [Tartim(gunOnce, 280)]).Count);

    [Theory]
    [InlineData(381, OnemDerecesi.Orta)]   // %4,75 kayıp
    [InlineData(380, OnemDerecesi.Yuksek)] // Tam %5 kayıp
    public void YuzdeBesVeUstuKayipYuksekOnemlidir(int sonKilo, OnemDerecesi beklenen) =>
        Assert.Equal(beklenen, Assert.Single(Calistir(_kural, Hayvan(), [Tartim(20, 400), Tartim(2, sonKilo)])).OnemDerecesi);
}

public class DusukVerimKuraliTestleri
{
    private readonly DusukVerimKurali _kural = new();

    [Theory]
    [InlineData(307, 1)] // 0,7 kg/gün: eşiğin altında
    [InlineData(308, 0)] // 0,8 kg/gün: tam eşik, yeterli
    [InlineData(299, 0)] // Kilo kaybı bu kuralın değil, KiloKaybiKurali'nın işi
    public void BuyukbastaEsikGunde800Gram(int sonKilo, int beklenenUyari) =>
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(Grup()), [Tartim(12, 300), Tartim(2, sonKilo)]).Count);

    [Fact]
    public void BesiGrubundaOlmayanHayvanDenetlenmez() =>
        Assert.Empty(Calistir(_kural, Hayvan(Grup(GrupAmaci.Sagmal)), [Tartim(12, 300), Tartim(2, 301)]));

    [Fact]
    public void EsikKategoriyeGoreDegisir() =>
        // Günde 200 gram koyun için yeterli, dana için azdır.
        Assert.Empty(Calistir(_kural, Hayvan(Grup(), kategori: HayvanKategorisi.Kucukbas), [Tartim(12, 40), Tartim(2, 42)]));

    [Fact]
    public void AtDenetlenmez() =>
        Assert.Empty(Calistir(_kural, Hayvan(Grup(), kategori: HayvanKategorisi.TekTirnakli), [Tartim(12, 400), Tartim(2, 401)]));

    [Theory]
    [InlineData(6, 0)]
    [InlineData(7, 1)]
    public void YediGundenKisaAralikDegerlendirilmez(int aralik, int beklenenUyari) =>
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(Grup()), [Tartim(2 + aralik, 300), Tartim(2, 301)]).Count);
}

public class SutDususuKuraliTestleri
{
    private readonly SutDususuKurali _kural = new();

    /// <summary>Son kayıttan önceki her kayıt 30 litredir.</summary>
    private static SutKaydi[] Kayitlar(int oncekiSayisi, decimal son, int sonGunOnce = 0, int oncekiLaktasyon = 1) =>
        [.. Enumerable.Range(1, oncekiSayisi).Select(i => Sut(sonGunOnce + i, 30, oncekiLaktasyon)), Sut(sonGunOnce, son)];

    [Fact]
    public void YuzdeYirmidenAzDususteUyarmaz() =>
        Assert.Empty(Calistir(_kural, Hayvan(), sutler: Kayitlar(7, 24.5m)));

    [Theory]
    [InlineData(24, OnemDerecesi.Orta)]   // Tam %20
    [InlineData(18, OnemDerecesi.Yuksek)] // Tam %40
    public void DususOraninaGoreOnemDegisir(int son, OnemDerecesi beklenen) =>
        Assert.Equal(beklenen, Assert.Single(Calistir(_kural, Hayvan(), sutler: Kayitlar(7, son))).OnemDerecesi);

    [Theory]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    public void EnAzUcOncekiKayitGerekir(int oncekiSayisi, int beklenenUyari) =>
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(), sutler: Kayitlar(oncekiSayisi, 10)).Count);

    [Fact]
    public void OncekiLaktasyonlaKarsilastirilmaz() =>
        Assert.Empty(Calistir(_kural, Hayvan(), sutler: Kayitlar(7, 10, oncekiLaktasyon: 2)));

    [Theory]
    [InlineData(3, 1)]
    [InlineData(4, 0)]
    public void EskiKayitDikkateAlinmaz(int sonGunOnce, int beklenenUyari) =>
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(), sutler: Kayitlar(7, 10, sonGunOnce)).Count);
}

public class YemlemeEksikKuraliTestleri
{
    private readonly YemlemeEksikKurali _kural = new();

    [Fact]
    public void HicKayitYoksaUyarir()
    {
        Uyari uyari = Assert.Single(Calistir(_kural, Hayvan(Grup())));

        Assert.Equal(OnemDerecesi.Yuksek, uyari.OnemDerecesi);
        Assert.Null(uyari.HayvanId); // Uyarı hayvana değil, grubun padoğuna aittir.
        Assert.Equal(7, uyari.PadokId);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    public void IkiGundurKayitYoksaUyarir(int sonKayitGunOnce, int beklenenUyari) =>
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(Grup()), yemlemeler: [Yemleme(sonKayitGunOnce, 100, 1)]).Count);

    [Theory]
    [InlineData(79, 1)]
    [InlineData(80, 0)] // Rasyonun tam %80'i yeterli
    public void RasyonunYuzdeSekseniVerilmediyseUyarir(int verilenKg, int beklenenUyari) =>
        // Rasyon hayvan başı 10 kg, 10 hayvan: 100 kg gerekir. Verilen yem iki kayda bölünür, kural toplar.
        Assert.Equal(beklenenUyari, Calistir(_kural, Hayvan(Grup(rasyonKg: 10), adet: 10),
            yemlemeler: [Yemleme(0, 50, 10), Yemleme(0, verilenKg - 50, 10)]).Count);
}
