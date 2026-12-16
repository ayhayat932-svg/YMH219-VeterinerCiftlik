namespace VeterinerCiftlik.Entities;

/// <summary>
/// Program ayarı (anahtar → değer). Şu an veteriner şifresinin özeti (hash) burada tutulur;
/// şifrenin kendisi hiçbir yerde saklanmaz.
/// </summary>
public class Ayar : BaseEntity
{
    public string Anahtar { get; set; } = string.Empty;
    public string Deger { get; set; } = string.Empty;
}