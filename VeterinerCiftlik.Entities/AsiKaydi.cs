namespace VeterinerCiftlik.Entities;

/// <summary>Hayvana yapılan aşı (kümeste: verilen ilaç) ve tarihi.</summary>
public class AsiKaydi : BaseEntity
{
    private string _asiAdi = string.Empty;
    private DateTime _tarih = DateTime.Today;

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
}