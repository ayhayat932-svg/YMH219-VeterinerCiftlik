using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>Sığır, Koyun, Keçi gibi türler.</summary>
public class HayvanTuru : BaseEntity
{
    // Alan (field) private, dışarıya sadece property açılır: kapsülleme.
    // EF Core "_ad" adındaki alanı "Ad" property'sinin arka alanı olarak tanır ve
    // veritabanından okurken doğrudan buraya yazar; doğrulama sadece bizim atamalarımızda çalışır.
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = ZorunluMetin(value, "Tür adı", 50);
    }

    public HayvanKategorisi Kategori { get; set; }

    // ---- İlişkiler (navigation property) ----
    // Bir türe ait birden çok hayvan ve grup olabilir (bire-çok ilişki).
    public ICollection<Hayvan> Hayvanlar { get; set; } = new List<Hayvan>();
    public ICollection<Grup> Gruplar { get; set; } = new List<Grup>();

    /// <summary>Sadece bu türe verilen yemler (ortak yemler burada yer almaz).</summary>
    public ICollection<Yem> Yemler { get; set; } = new List<Yem>();

    /// <summary>ComboBox gibi listelerde nesne yerine adın görünmesi için.</summary>
    public override string ToString() => Ad;
}
