using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Sağmal hayvanın bir günlük süt verimi. Her kayıt, o günü kapsayan laktasyona bağlıdır;
/// laktasyonu kullanıcı seçmez, servis tarihe göre bulur.
/// </summary>
public class SutKaydi : BaseEntity
{
    private DateTime _tarih = DateTime.Today;
    private decimal _gunlukVerimLt;

    public DateTime Tarih
    {
        get => _tarih;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Süt kaydı tarihi ileri bir tarih olamaz.");
            _tarih = value;
        }
    }

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    public int LaktasyonId { get; set; }
    public Laktasyon Laktasyon { get; set; } = null!;

    /// <summary>O gün sağılan toplam süt (lt).</summary>
    public decimal GunlukVerimLt
    {
        get => _gunlukVerimLt;
        set
        {
            if (value > 100)
                throw new ArgumentException("Günlük verim 100 litreden fazla olamaz.");
            _gunlukVerimLt = PozitifSayi(value, "Günlük verim");
        }
    }

    /// <summary>Laktasyonun kaçıncı günü (sağımın 1. günü = laktasyon başlangıcı). Laktasyon yüklenmemişse boş.</summary>
    [NotMapped]
    public int? LaktasyonGunu => Laktasyon is null ? null : (Tarih.Date - Laktasyon.Baslangic).Days + 1;
}
