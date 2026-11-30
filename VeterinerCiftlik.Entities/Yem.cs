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

    public ICollection<RasyonDetay> RasyonDetaylari { get; set; } = new List<RasyonDetay>();
    public ICollection<YemlemeKaydi> YemlemeKayitlari { get; set; } = new List<YemlemeKaydi>();

    public override string ToString() => Ad;
}
