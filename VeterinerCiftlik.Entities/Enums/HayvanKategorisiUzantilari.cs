namespace VeterinerCiftlik.Entities.Enums;

/// <summary>Kategoriye göre değişen kayıt biçimi: kimlik alanının adı ve sürü olarak tutulup tutulmadığı.</summary>
public static class HayvanKategorisiUzantilari
{
    /// <summary>
    /// Kanatlılar tek tek değil sürü olarak (adet ile) kaydedilir; diğerleri tek tek.
    /// </summary>
    public static bool SuruOlarakTutulurMu(this HayvanKategorisi kategori) => kategori == HayvanKategorisi.Kanatli;

    /// <summary>Hayvan.KupeNo alanının bu kategorideki adı: Küpe No, Adı ya da Sürü Adı.</summary>
    public static string KimlikEtiketi(this HayvanKategorisi kategori) => kategori switch
    {
        HayvanKategorisi.Kanatli => "Sürü Adı",
        HayvanKategorisi.TekTirnakli => "Adı",
        _ => "Küpe No"
    };

    /// <summary>Büyükbaş ve küçükbaşta kimlik bir küpe numarasıdır (büyük harfle saklanır).</summary>
    public static bool KupeliMi(this HayvanKategorisi kategori) =>
        kategori is HayvanKategorisi.Buyukbas or HayvanKategorisi.Kucukbas;
}
