using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Sistemin ürettiği uyarı.
/// Tespiti kurallar yapar (güvenilir), yapay zeka sadece AIYorumu alanına açıklama / olası neden yazar.
/// Uyarı bir hayvana (kilo kaybı) ya da bir padoğa (kamera) ait olabilir; ikisi de nullable.
/// </summary>
public class Uyari : BaseEntity
{
    private string _mesaj = string.Empty;
    private string? _aiYorumu;

    public int? HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public int? PadokId { get; set; }
    public Padok? Padok { get; set; }

    public UyariTuru Tur { get; set; }

    public OnemDerecesi OnemDerecesi { get; set; } = OnemDerecesi.Orta;

    /// <summary>Kuralın ürettiği kısa açıklama, ör. "TR-1023: son 14 günde 12 kg kayıp".</summary>
    public string Mesaj
    {
        get => _mesaj;
        set => _mesaj = ZorunluMetin(value, "Uyarı mesajı", 500);
    }

    /// <summary>Yapay zekanın yorumu. API'ye ulaşılamazsa boş kalır, uyarı yine de görünür.</summary>
    public string? AIYorumu
    {
        get => _aiYorumu;
        set => _aiYorumu = IstegeBagliMetin(value, "Yapay zeka yorumu", 4000);
    }

    public DateTime Tarih { get; set; } = DateTime.Now;

    public bool OkunduMu { get; set; }
}
