using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Bir gruba belirli bir günde verilen yem.
/// Hayvan başı tüketim = ToplamKg / HayvanSayisi. Yem dönüşüm oranı bundan hesaplanır.
/// </summary>
public class YemlemeKaydi : BaseEntity
{
    private DateTime _tarih = DateTime.Today;
    private decimal _toplamKg;
    private int _hayvanSayisi;

    public DateTime Tarih
    {
        get => _tarih;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Yemleme tarihi ileri bir tarih olamaz.");
            _tarih = value;
        }
    }

    public int GrupId { get; set; }
    public Grup Grup { get; set; } = null!;

    public int YemId { get; set; }
    public Yem Yem { get; set; } = null!;

    public decimal ToplamKg
    {
        get => _toplamKg;
        set => _toplamKg = PozitifSayi(value, "Toplam miktar");
    }

    /// <summary>
    /// O gün gruptaki hayvan sayısı. Kayıt anında saklanır, çünkü grup mevcudu
    /// sonradan değişse bile geçmiş günün hesabı doğru kalmalıdır.
    /// </summary>
    public int HayvanSayisi
    {
        get => _hayvanSayisi;
        set => _hayvanSayisi = (int)PozitifSayi(value, "Hayvan sayısı");
    }

    [NotMapped]
    public decimal HayvanBasiKg => HayvanSayisi == 0 ? 0 : ToplamKg / HayvanSayisi;
}
