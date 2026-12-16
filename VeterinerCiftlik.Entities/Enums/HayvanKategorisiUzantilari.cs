namespace VeterinerCiftlik.Entities.Enums;

/// <summary>Kategoriye göre değişen kayıt biçimi: kimlik alanının adı ve sürü olarak tutulup tutulmadığı.</summary>
public static class HayvanKategorisiUzantilari
{
    /// <summary>
    /// Kanatlılar tek tek değil sürü olarak (adet ile) kaydedilir; diğerleri tek tek.
    /// </summary>
    public static bool SuruOlarakTutulurMu(this HayvanKategorisi kategori) => kategori == HayvanKategorisi.Kanatli;

    /// <summary>Hayvan.KupeNo alanının bu kategorideki adı: Küpe No, Adı ya da Kümes / Sürü.</summary>
    public static string KimlikEtiketi(this HayvanKategorisi kategori) => kategori switch
    {
        HayvanKategorisi.Kanatli => "Kümes / Sürü",
        HayvanKategorisi.TekTirnakli => "Adı",
        _ => "Küpe No"
    };

    /// <summary>
    /// Aşı kaydındaki "aşı adı" alanının bu kategorideki adı: kümeste tek tek aşı değil,
    /// suya / yeme katılan ilaç verildiği için "Verilen İlaç".
    /// </summary>
    public static string AsiEtiketi(this HayvanKategorisi kategori) =>
        kategori == HayvanKategorisi.Kanatli ? "Verilen İlaç" : "Aşı";

    /// <summary>Büyükbaş ve küçükbaşta kimlik bir küpe numarasıdır (büyük harfle saklanır).</summary>
    public static bool KupeliMi(this HayvanKategorisi kategori) =>
        kategori is HayvanKategorisi.Buyukbas or HayvanKategorisi.Kucukbas;
}
