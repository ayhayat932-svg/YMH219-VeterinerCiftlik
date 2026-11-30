using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Hayvanın hangi tarihler arasında hangi grupta kaldığı.
/// Yemleme grup bazında olduğu için, bir hayvanın geçmişte ne kadar yem yediğini
/// hesaplamak için o tarihte hangi grupta olduğunu bilmemiz gerekir.
/// </summary>
public class GrupGecmisi : BaseEntity
{
    private DateTime _girisTarihi = DateTime.Today;
    private DateTime? _cikisTarihi;

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    public int GrupId { get; set; }
    public Grup Grup { get; set; } = null!;

    public DateTime GirisTarihi
    {
        get => _girisTarihi;
        set => _girisTarihi = value;
    }

    /// <summary>Null ise hayvan hâlâ bu gruptadır.</summary>
    public DateTime? CikisTarihi
    {
        get => _cikisTarihi;
        set
        {
            if (value is not null && value < _girisTarihi)
                throw new ArgumentException("Çıkış tarihi giriş tarihinden önce olamaz.");
            _cikisTarihi = value;
        }
    }

    [NotMapped]
    public bool HalenGruptaMi => CikisTarihi is null;
}
