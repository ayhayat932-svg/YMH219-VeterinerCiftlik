using System.Globalization;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.Tests;

public class VeterinerSifresiTestleri
{
    [Fact]
    public void SadeceDogruSifreKabulEdilir()
    {
        string ozet = VeterinerYetkisi.Ozetle("deneme-1");

        Assert.True(VeterinerYetkisi.Dogrula("deneme-1", ozet));
        Assert.False(VeterinerYetkisi.Dogrula("Deneme-1", ozet));
    }

    [Fact]
    public void SifreninKendisiSaklanmaz() =>
        Assert.DoesNotContain("deneme-1", VeterinerYetkisi.Ozetle("deneme-1"));

    [Fact]
    public void AyniSifreninOzetiHerSeferindeFarklidir() => // Rastgele tuz (salt) sayesinde.
        Assert.NotEqual(VeterinerYetkisi.Ozetle("deneme-1"), VeterinerYetkisi.Ozetle("deneme-1"));

    [Theory]
    [InlineData("")]
    [InlineData("deneme-1")]
    [InlineData("md5$1$a$b")]
    public void TaninmayanOzetReddedilir(string kayitli) =>
        Assert.False(VeterinerYetkisi.Dogrula("deneme-1", kayitli));
}

public class AsiAdiTestleri
{
    [Theory]
    [InlineData("Şap", " ŞAP ", true)]
    [InlineData("Çiçek", "ÇİÇEK", true)] // Türkçe i / İ
    [InlineData("Şap", "Brusella", false)]
    public void BoslukVeHarfBuyukluguFarkEtmez(string a, string b, bool beklenen)
    {
        CultureInfo onceki = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        try
        {
            Assert.Equal(beklenen, AsiProgramiServisi.AyniAsiMi(a, b));
        }
        finally
        {
            CultureInfo.CurrentCulture = onceki;
        }
    }
}
