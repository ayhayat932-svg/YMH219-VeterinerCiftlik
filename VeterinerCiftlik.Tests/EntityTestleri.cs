using System.Globalization;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Tests;

/// <summary>Kapsülleme: sınıflar geçersiz değeri kabul etmez.</summary>
public class EntityTestleri
{
    private static readonly DateTime Yarin = DateTime.Today.AddDays(1);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void KupeNoBosOlamaz(string kupeNo) =>
        Assert.Throws<ArgumentException>(() => new Hayvan { KupeNo = kupeNo });

    [Fact]
    public void KupeNoBasindakiVeSonundakiBosluklarSilinir() =>
        Assert.Equal("TR-1", new Hayvan { KupeNo = "  TR-1 " }.KupeNo);

    [Fact]
    public void AdetEnAzBirdir() => Assert.Throws<ArgumentException>(() => new Hayvan { Adet = 0 });

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void KiloSifirdanBuyukOlmalidir(int kilo) =>
        Assert.Throws<ArgumentException>(() => new Tartim { Kilo = kilo });

    [Fact]
    public void IleriTarihKabulEdilmez()
    {
        Assert.Throws<ArgumentException>(() => new Hayvan { GirisTarihi = Yarin });
        Assert.Throws<ArgumentException>(() => new Tartim { Tarih = Yarin });
        Assert.Throws<ArgumentException>(() => new SutKaydi { Tarih = Yarin });
        Assert.Throws<ArgumentException>(() => new Tohumlama { Tarih = Yarin });
    }

    [Fact]
    public void GunlukSutYuzLitreyiGecemez() =>
        Assert.Throws<ArgumentException>(() => new SutKaydi { GunlukVerimLt = 100.1m });

    [Fact]
    public void BeklenenDogumTohumlamadan283GunSonradir() =>
        Assert.Equal(new DateTime(2025, 10, 11), new Tohumlama { Tarih = new DateTime(2025, 1, 1) }.BeklenenDogum);

    [Fact]
    public void GebeDegilseBeklenenDogumYoktur() =>
        Assert.Null(new Tohumlama { GebelikSonucu = GebelikSonucu.GebeDegil }.BeklenenDogum);

    [Theory]
    [InlineData("2025-01-31", false)]
    [InlineData("2025-02-01", true)] // İlk gün dahil
    [InlineData("2025-06-30", true)] // Son gün dahil
    [InlineData("2025-07-01", false)]
    public void LaktasyonSadeceKendiTarihleriniKapsar(string tarih, bool beklenen)
    {
        var laktasyon = new Laktasyon { Baslangic = new DateTime(2025, 2, 1), Bitis = new DateTime(2025, 6, 30) };

        Assert.Equal(beklenen, laktasyon.TarihiKapsarMi(DateTime.Parse(tarih, CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void RasyonMaliyetiYemlerinToplamidir()
    {
        var rasyon = new Rasyon
        {
            Ad = "Besi",
            Detaylar =
            [
                new RasyonDetay { HayvanBasiGunlukKg = 5, Yem = new Yem { Ad = "Arpa", BirimFiyat = 10 } },
                new RasyonDetay { HayvanBasiGunlukKg = 2, Yem = new Yem { Ad = "Yonca", BirimFiyat = 8 } }
            ]
        };

        Assert.Equal(7, rasyon.HayvanBasiGunlukKg);
        Assert.Equal(66, rasyon.HayvanBasiGunlukMaliyet);
    }
}
