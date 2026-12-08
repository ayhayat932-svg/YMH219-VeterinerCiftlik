using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Yapılan aşı ve bir sonraki doz tarihi.
/// AsiGecikmesiKurali, SonrakiAsiTarihi geçmiş kayıtlar için uyarı üretecek.
/// </summary>
public class AsiKaydi : BaseEntity
{
    private string _asiAdi = string.Empty;
    private DateTime _tarih = DateTime.Today;
    private DateTime? _sonrakiAsiTarihi;

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    public string AsiAdi
    {
        get => _asiAdi;
        set => _asiAdi = ZorunluMetin(value, "Aşı adı", 100);
    }

    public DateTime Tarih
    {
        get => _tarih;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Aşı tarihi ileri bir tarih olamaz.");
            _tarih = value;
        }
    }

    /// <summary>Tek dozluk aşılarda null.</summary>
    public DateTime? SonrakiAsiTarihi
    {
        get => _sonrakiAsiTarihi;
        set
        {
            if (value is not null && value <= _tarih)
                throw new ArgumentException("Sonraki aşı tarihi, aşı tarihinden sonra olmalıdır.");
            _sonrakiAsiTarihi = value;
        }
    }

    /// <summary>
    /// Sonraki dozun durumu ("Gecikti (3 gün)", "Yaklaşıyor (5 gün)", "Yapıldı"...).
    /// Tek kayda bakılarak bilinemez (sonraki doz yapılmış olabilir); AsiKaydiServisi.Listele doldurur.
    /// </summary>
    [NotMapped]
    public string? SonrakiDozDurumu { get; set; }

    /// <summary>
    /// Bekleyen sonraki doza kalan gün (geçmişse negatif). Doz yapıldıysa ya da tek dozluksa null.
    /// AsiKaydiServisi.Listele doldurur.
    /// </summary>
    [NotMapped]
    public int? KalanGun { get; set; }
}
