using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Bir grubun günlük yem karışımı (reçetesi).
/// Hangi yemden hayvan başı kaç kg verileceği RasyonDetay satırlarında tutulur.
/// </summary>
public class Rasyon : BaseEntity
{
    private string _ad = string.Empty;
    private string? _aciklama;

    public string Ad
    {
        get => _ad;
        set => _ad = ZorunluMetin(value, "Rasyon adı", 50);
    }

    public string? Aciklama
    {
        get => _aciklama;
        set => _aciklama = IstegeBagliMetin(value, "Açıklama");
    }

    public ICollection<RasyonDetay> Detaylar { get; set; } = new List<RasyonDetay>();
    public ICollection<Grup> Gruplar { get; set; } = new List<Grup>();

    // ---- Hesaplanan özellikler (satırlar ve yemleri yüklenmişse doğrudur; RasyonServisi.Listele yükler) ----

    [NotMapped]
    public decimal HayvanBasiGunlukKg => Detaylar.Sum(d => d.HayvanBasiGunlukKg);

    /// <summary>Bir hayvanın bu rasyonla günlük yem maliyeti (TL) = Σ (kg × kg fiyatı).</summary>
    [NotMapped]
    public decimal HayvanBasiGunlukMaliyet => Detaylar.Sum(d => d.HayvanBasiGunlukKg * (d.Yem?.BirimFiyat ?? 0));

    public override string ToString() => Ad;
}
