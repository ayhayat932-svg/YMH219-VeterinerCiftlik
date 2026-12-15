using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>Depodaki yem çeşidi (arpa, saman, silaj...).</summary>
public class Yem : BaseEntity
{
    private string _ad = string.Empty;
    private decimal _birimFiyat;
    private decimal _stok;

    public string Ad
    {
        get => _ad;
        set => _ad = ZorunluMetin(value, "Yem adı", 50);
    }

    public YemTuru Tur { get; set; }

    /// <summary>1 kg yemin fiyatı (TL). Yem maliyeti hesabında kullanılır.</summary>
    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set => _birimFiyat = NegatifOlmayanSayi(value, "Birim fiyat");
    }

    /// <summary>Depodaki miktar (kg). Yemleme kaydı girildikçe azalır.</summary>
    public decimal Stok
    {
        get => _stok;
        set => _stok = NegatifOlmayanSayi(value, "Stok");
    }

    /// <summary>
    /// Yemin hangi hayvan kategorisi için olduğu. Null ise bütün hayvanlara verilebilir (saman, yonca, mısır gibi ortak yemler).
    /// Örn. etlik piliç yemi sadece kanatlılara (tavuk, ördek...), at peleti sadece tek tırnaklılara verilir.
    /// Türe değil kategoriye bağlanır: çiftlikte beslenen hayvan grupları bellidir ve
    /// yeni bir kanatlı türü (ör. hindi) eklendiğinde kanatlı yemleri ona da kendiliğinden uygun olur.
    /// </summary>
    public HayvanKategorisi? Kategori { get; set; }

    public ICollection<RasyonDetay> RasyonDetaylari { get; set; } = new List<RasyonDetay>();
    public ICollection<YemlemeKaydi> YemlemeKayitlari { get; set; } = new List<YemlemeKaydi>();

    /// <summary>Listelerde gösterilen kategori adı; ortak yemse "Tüm hayvanlar".</summary>
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string KategoriAdi => Kategori is HayvanKategorisi k ? k.GorunenAd() : "Tüm hayvanlar";

    /// <summary>Bu yem verilen kategorideki hayvanlara verilebilir mi? (Ortak yem her kategoriye verilir.)</summary>
    public bool KategoriyeUygunMu(HayvanKategorisi kategori) => Kategori is null || Kategori == kategori;

    public override string ToString() => Ad;
}
