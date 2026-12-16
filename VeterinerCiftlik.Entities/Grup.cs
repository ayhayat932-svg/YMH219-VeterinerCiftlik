using System.ComponentModel.DataAnnotations.Schema;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Yemleme grubu (Besi Sığırları, Sağmal İnekler, Kuzular...).
/// Yemleme hayvan başına değil grup başına yapılır.
/// </summary>
public class Grup : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = ZorunluMetin(value, "Grup amacı", 50);
    }

    public GrupAmaci Amac { get; set; }

    // ---- İlişkiler ----
    // "XxxId" yabancı anahtar (foreign key) sütunudur, "Xxx" ise o kayda giden nesnedir.
    // EF Core bu isim eşleşmesinden ilişkiyi kendisi anlar.

    public int HayvanTuruId { get; set; }

    // "= null!" : bu alan veritabanından okunurken EF Core tarafından doldurulur.
    // Derleyicinin "null olabilir" uyarısını susturur; ilişki zorunludur.
    public HayvanTuru HayvanTuru { get; set; } = null!;

    // int? : grup henüz bir padoğa yerleştirilmemiş olabilir (isteğe bağlı ilişki).
    public int? PadokId { get; set; }
    public Padok? Padok { get; set; }

    /// <summary>Grubun günlük yem karışımı. Henüz belirlenmemiş olabilir.</summary>
    public int? RasyonId { get; set; }
    public Rasyon? Rasyon { get; set; }

    public ICollection<Hayvan> Hayvanlar { get; set; } = new List<Hayvan>();
    public ICollection<GrupGecmisi> GrupGecmisleri { get; set; } = new List<GrupGecmisi>();
    public ICollection<YemlemeKaydi> YemlemeKayitlari { get; set; } = new List<YemlemeKaydi>();

    /// <summary>
    /// Gruptaki hayvan sayısı: kayıt sayısı değil adetlerin toplamı (500'lük bir tavuk sürüsü 500 sayılır).
    /// Hayvanlar da yüklenmişse doğrudur (GrupServisi.Listele yükler).
    /// </summary>
    [NotMapped]
    public int HayvanSayisi => Hayvanlar.Sum(h => h.Adet);

    public override string ToString() => Ad;
}
