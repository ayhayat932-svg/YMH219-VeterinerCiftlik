namespace VeterinerCiftlik.Entities;

/// <summary>
/// Hatırlatılan tek bir aşı: hangi hayvana, hangi aşı, hangi tarihte yapılmalı.
/// (HayvanId, AsiAdi, PlanlananTarih) benzersizdir: aynı aşı aynı tarih için bir kez hatırlatılır.
/// Aşı yapılıp kaydedilince bir sonraki tarih değişir ve yeni döngüde yeniden hatırlatılır.
/// </summary>
public class AsiHatirlatmaKalemi : BaseEntity
{
    public int AsiHatirlatmasiId { get; set; }
    public AsiHatirlatmasi AsiHatirlatmasi { get; set; } = null!;

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    public string AsiAdi { get; set; } = string.Empty;

    public DateTime PlanlananTarih { get; set; }
}