using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;
using static VeterinerCiftlik.Tests.VeriYardimcisi;

namespace VeterinerCiftlik.Tests;

public class CiftlikOzetiTestleri
{
    private static CiftlikOzeti Hesapla(Hayvan[]? hayvanlar = null, SutKaydi[]? sutler = null, YaklasanAsi[]? asilar = null) =>
        CiftlikOzeti.Hesapla(Bugun, hayvanlar ?? [], sutler ?? [], [], asilar ?? []);

    [Fact]
    public void KanatlilarToplamaKatilirAmaTurDagilimindaYoktur()
    {
        CiftlikOzeti ozet = Hesapla([Hayvan(), Hayvan(), Hayvan(kategori: HayvanKategorisi.Kanatli, adet: 800)]);

        Assert.Equal(802, ozet.ToplamHayvan);
        Assert.Equal(800, ozet.KanatliSayisi);
        Assert.Equal(2, Assert.Single(ozet.TurDagilimi).Adet);
    }

    [Fact]
    public void AyniGununSutuToplanir()
    {
        CiftlikOzeti ozet = Hesapla(sutler: [Sut(0, 20), Sut(0, 25.5m), Sut(1, 40)]);

        Assert.Equal(45.5m, ozet.BugunkuSut);
        Assert.Equal(new GunlukSut(GunOnce(1), 40), ozet.OncekiSut);
        Assert.Equal([GunOnce(1), Bugun], ozet.SonGunlerinSutu.Select(g => g.Tarih));
    }

    [Fact]
    public void BugunKayitYoksaSonKayitliGunGosterilir()
    {
        CiftlikOzeti ozet = Hesapla(sutler: [Sut(5, 30), Sut(9, 28)]);

        Assert.Null(ozet.BugunkuSut);
        Assert.Equal(GunOnce(5), ozet.OncekiSut?.Tarih);
    }

    [Theory]
    [InlineData(29, 1)] // Bugün dahil 30 gün
    [InlineData(30, 0)]
    public void SutGrafigiSon30GunuKapsar(int gunOnce, int beklenenGun) =>
        Assert.Equal(beklenenGun, Hesapla(sutler: [Sut(gunOnce, 30)]).SonGunlerinSutu.Count);

    [Fact]
    public void TarihiGecenAsilarAyriSayilir()
    {
        var program = new AsiProgrami { AsiAdi = "Şap", TekrarGun = 180 };
        YaklasanAsi Asi(int kalan) => new(Hayvan(), program, Bugun.AddDays(kalan), null, kalan);

        CiftlikOzeti ozet = Hesapla(asilar: [Asi(-4), Asi(0), Asi(2)]);

        Assert.Equal(3, ozet.YaklasanAsi);
        Assert.Equal(1, ozet.GecikenAsi);
    }
}
