using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Hayvanın belirli bir gündeki canlı ağırlığı.
/// İki tartım arasındaki fark / gün sayısı = günlük canlı ağırlık artışı (besinin temel ölçüsü).
/// </summary>
public class Tartim : BaseEntity
{
    private DateTime _tarih = DateTime.Today;
    private decimal _kilo;

    public DateTime Tarih
    {
        get => _tarih;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Tartım tarihi ileri bir tarih olamaz.");
            _tarih = value;
        }
    }

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    public decimal Kilo
    {
        get => _kilo;
        set => _kilo = PozitifSayi(value, "Kilo");
    }

    // ---- Hesaplanan değerler: veritabanında yok, TartimServisi.Listele doldurur ----

    /// <summary>Bir önceki tartımdaki kilo (ilk tartımda çiftliğe giriş kilosu).</summary>
    [NotMapped]
    public decimal? OncekiKilo { get; set; }

    /// <summary>Günlük canlı ağırlık artışı (kg/gün) = (kilo − önceki kilo) / geçen gün.</summary>
    [NotMapped]
    public decimal? GunlukArtis { get; set; }
}
