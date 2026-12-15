namespace VeterinerCiftlik.Business;

/// <summary>
/// Uyarı kurallarının kullandığı eşik değerleri tek yerde.
/// Değerler başlangıç için seçilmiş örnek eşiklerdir; akademik kaynaklarla doğrulanıp güncellenmelidir
/// (her eşiğin yanına kaynağı not edilebilir).
/// </summary>
public static class UyariEsikleri
{
    // ---- Kilo kaybı ----

    /// <summary>Bu oranın üstündeki kayıp "Yüksek" önemdedir (0,05 = %5).</summary>
    public const decimal KiloKaybiYuksekOran = 0.05m;

    /// <summary>Son tartım bundan eskiyse hayvan değerlendirilmez (güncel bilgi yok).</summary>
    public const int TartimGuncellikGunu = 30;

    // ---- Düşük verim (besi) ----

    /// <summary>Besideki büyükbaş için beklenen en düşük günlük canlı ağırlık artışı (kg/gün).</summary>
    public const decimal BuyukbasEnDusukGunlukArtis = 0.8m;

    /// <summary>Besideki küçükbaş için beklenen en düşük günlük canlı ağırlık artışı (kg/gün).</summary>
    public const decimal KucukbasEnDusukGunlukArtis = 0.15m;

    /// <summary>Besideki kanatlı (etlik piliç) için beklenen en düşük günlük canlı ağırlık artışı (kg/gün).</summary>
    public const decimal KanatliEnDusukGunlukArtis = 0.04m;

    // Tek tırnaklılar (at) besi amacıyla tutulmadığı için düşük verim kuralı onlara uygulanmaz.

    /// <summary>Kategoriye göre beklenen en düşük günlük artış; null ise bu kategoride verim denetlenmez.</summary>
    public static decimal? EnDusukGunlukArtis(Entities.Enums.HayvanKategorisi kategori) => kategori switch
    {
        Entities.Enums.HayvanKategorisi.Buyukbas => BuyukbasEnDusukGunlukArtis,
        Entities.Enums.HayvanKategorisi.Kucukbas => KucukbasEnDusukGunlukArtis,
        Entities.Enums.HayvanKategorisi.Kanatli => KanatliEnDusukGunlukArtis,
        _ => null
    };

    /// <summary>İki tartım arası bundan kısaysa artış hesabı güvenilir sayılmaz (tartım hatası etkisi büyük).</summary>
    public const int VerimEnAzGun = 7;

    // ---- Aşı ----

    /// <summary>Bu kadar günden fazla geciken aşı "Yüksek" önemdedir.</summary>
    public const int AsiGecikmesiYuksekGun = 7;

    // ---- Yemleme ----

    /// <summary>Grubun bu kadar gündür yemleme kaydı yoksa uyarı verilir (bugün dahil).</summary>
    public const int YemlemeKayitsizGun = 2;

    /// <summary>Verilen yem, rasyonun bu oranından azsa "eksik yemleme" sayılır (0,8 = %80).</summary>
    public const decimal YemlemeEnAzRasyonOrani = 0.8m;

    // ---- Süt ----

    /// <summary>Son süt, önceki kayıtların ortalamasından bu oranda düşükse uyarı (0,2 = %20).</summary>
    public const decimal SutDususOrani = 0.2m;

    /// <summary>Bu oranda düşüş "Yüksek" önemdedir (0,4 = %40).</summary>
    public const decimal SutDususYuksekOran = 0.4m;

    /// <summary>Ortalama için bakılan önceki kayıt sayısı ve gereken en az kayıt.</summary>
    public const int SutKarsilastirmaKayit = 7;
    public const int SutEnAzKayit = 3;

    /// <summary>Son süt kaydı bundan eskiyse değerlendirilmez.</summary>
    public const int SutGuncellikGunu = 3;
}
