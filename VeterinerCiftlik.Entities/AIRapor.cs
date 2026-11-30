using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Yapay zekanın ürettiği rapor.
/// Genel rapor: uygulama açılışında son rapordan bu yana 7 gün geçtiyse otomatik üretilir.
/// </summary>
public class AIRapor : BaseEntity
{
    private string _icerik = string.Empty;

    public RaporTuru Tur { get; set; }

    /// <summary>Sadece Tur = Hayvan olan raporlarda dolu.</summary>
    public int? HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    // Rapor metni uzun olabileceği için uzunluk sınırı koymuyoruz (veritabanında nvarchar(max)).
    public string Icerik
    {
        get => _icerik;
        set => _icerik = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Rapor içeriği boş olamaz.")
            : value.Trim();
    }
}
