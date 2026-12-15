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
    /// Yemin hangi hayvan türü için olduğu. Null ise tüm türlere verilebilir (saman, yonca, mısır gibi ortak yemler).
    /// Örn. etlik piliç yemi sadece tavuğa, at peleti sadece ata verilir.
    /// </summary>
    public int? HayvanTuruId { get; set; }
    public HayvanTuru? HayvanTuru { get; set; }

    public ICollection<RasyonDetay> RasyonDetaylari { get; set; } = new List<RasyonDetay>();
    public ICollection<YemlemeKaydi> YemlemeKayitlari { get; set; } = new List<YemlemeKaydi>();

    /// <summary>Listelerde gösterilen tür adı; türe özel değilse "Tüm türler". (HayvanTuru yüklenmişse doğrudur.)</summary>
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string HayvanTuruAdi => HayvanTuruId is null ? "Tüm türler" : HayvanTuru?.Ad ?? "";

    /// <summary>Bu yem verilen türdeki hayvanlara verilebilir mi? (Türe özel değilse her türe verilir.)</summary>
    public bool TureUygunMu(int hayvanTuruId) => HayvanTuruId is null || HayvanTuruId == hayvanTuruId;

    public override string ToString() => Ad;
}
