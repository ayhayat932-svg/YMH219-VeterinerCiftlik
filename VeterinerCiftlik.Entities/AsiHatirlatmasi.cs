using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Aşı programına göre yaklaşan aşılar için bir kontrolde üretilen bildirim: çiftçiye ve veterinere ayrı metin.
/// Metinleri yapay zeka yazar; yapay zekaya ulaşılamazsa program hazır bir metin koyar.
/// İçindeki her hayvan / aşı / tarih <see cref="AsiHatirlatmaKalemi"/> olarak tutulur, aynı aşı iki kez hatırlatılmaz.
/// </summary>
public class AsiHatirlatmasi : BaseEntity
{
    private string _ciftciMesaji = string.Empty;
    private string _veterinerMesaji = string.Empty;
    private string? _epostaDurumu;

    /// <summary>Bildirimin oluşturulduğu an.</summary>
    public DateTime Tarih { get; set; } = DateTime.Now;

    public string CiftciMesaji
    {
        get => _ciftciMesaji;
        set => _ciftciMesaji = ZorunluMetin(value, "Çiftçi mesajı", 4000);
    }

    public string VeterinerMesaji
    {
        get => _veterinerMesaji;
        set => _veterinerMesaji = ZorunluMetin(value, "Veteriner mesajı", 4000);
    }

    /// <summary>Metinleri yapay zeka mı yazdı (false: hazır metin).</summary>
    public bool YapayZekaYazdi { get; set; }

    /// <summary>Çiftçiye e-posta gönderildi mi? Gönderilemediyse sonraki kontrolde tekrar denenir.</summary>
    public bool CiftciyeGonderildi { get; set; }

    /// <summary>Veterinere e-posta gönderildi mi? Gönderilemediyse sonraki kontrolde tekrar denenir.</summary>
    public bool VeterinereGonderildi { get; set; }

    /// <summary>E-posta sonucu ("Gönderildi: ...", "E-posta ayarlı değil", "Gönderilemedi: ...").</summary>
    public string? EpostaDurumu
    {
        get => _epostaDurumu;
        set => _epostaDurumu = value is { Length: > 500 } ? value[..500] : value;
    }

    public bool OkunduMu { get; set; }

    public ICollection<AsiHatirlatmaKalemi> Kalemler { get; set; } = new List<AsiHatirlatmaKalemi>();

    /// <summary>Listede gösterilen kısa özet, ör. "19.12 Şap: TR-100, TR-102".</summary>
    [NotMapped]
    public string Ozet => string.Join(" | ", Kalemler
        .GroupBy(k => (k.PlanlananTarih, k.AsiAdi))
        .OrderBy(g => g.Key.PlanlananTarih)
        .Select(g => $"{g.Key.PlanlananTarih:dd.MM} {g.Key.AsiAdi}: {string.Join(", ", g.Select(k => k.Hayvan?.KupeNo))}"));

    [NotMapped]
    public DateTime? EnYakinTarih => Kalemler.Count == 0 ? null : Kalemler.Min(k => k.PlanlananTarih);
}