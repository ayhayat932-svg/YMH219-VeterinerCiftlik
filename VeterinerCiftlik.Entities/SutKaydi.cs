using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>Sağmal hayvanın günlük süt verimi (sabah ve akşam sağımı).</summary>
public class SutKaydi : BaseEntity
{
    private DateTime _tarih = DateTime.Today;
    private decimal _sabahLt;
    private decimal _aksamLt;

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

    public decimal SabahLt
    {
        get => _sabahLt;
        set => _sabahLt = NegatifOlmayanSayi(value, "Sabah sütü");
    }

    public decimal AksamLt
    {
        get => _aksamLt;
        set => _aksamLt = NegatifOlmayanSayi(value, "Akşam sütü");
    }

    [NotMapped]
    public decimal ToplamLt => SabahLt + AksamLt;
}
