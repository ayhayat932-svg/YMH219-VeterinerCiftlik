namespace VeterinerCiftlik.Entities;

/// <summary>Veterinerin bir hayvan için girdiği muayene / tedavi kaydı; olay anındaki grubuyla.</summary>
public class SaglikKaydi : BaseEntity
{
    private DateTime _tarih = DateTime.Today;
    private string _teshis = string.Empty;
    private string? _tedavi;
    private string? _not;

    public DateTime Tarih
    {
        get => _tarih;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Sağlık kaydı tarihi ileri bir tarih olamaz.");
            _tarih = value;
        }
    }

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    /// <summary>
    /// Olay anında hayvanın bulunduğu grup (bilgi amaçlı). Formda o tarihteki grup önerilir,
    /// kullanıcı değiştirebilir ya da boş bırakabilir.
    /// </summary>
    public int? GrupId { get; set; }
    public Grup? Grup { get; set; }

    /// <summary>Veterinerin koyduğu teşhis. Zorunlu.</summary>
    public string Teshis
    {
        get => _teshis;
        set => _teshis = ZorunluMetin(value, "Teşhis", 500);
    }

    public string? Tedavi
    {
        get => _tedavi;
        set => _tedavi = IstegeBagliMetin(value, "Tedavi");
    }

    public string? Not
    {
        get => _not;
        set => _not = IstegeBagliMetin(value, "Not", 1000);
    }
}
