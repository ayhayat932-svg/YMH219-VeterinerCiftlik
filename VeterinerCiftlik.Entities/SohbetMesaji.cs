using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Veteriner asistanı sohbet ekranındaki bir mesaj.
/// Geçmiş mesajlar saklanır; böylece yapay zekaya önceki konuşma da bağlam olarak gönderilebilir.
/// </summary>
public class SohbetMesaji : BaseEntity
{
    private string _mesaj = string.Empty;

    public MesajGonderen Gonderen { get; set; }

    public string Mesaj
    {
        get => _mesaj;
        set => _mesaj = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Mesaj boş olamaz.")
            : value.Trim();
    }

    public DateTime Tarih { get; set; } = DateTime.Now;
}
