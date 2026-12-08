namespace VeterinerCiftlik.Business;

/// <summary>
/// Besi performans raporunun bir satırı (bir hayvan).
/// Bu bir veritabanı tablosu değil, hesaplanmış sonuçları taşıyan bir rapor nesnesidir.
/// </summary>
public class BesiPerformansSatiri
{
    public string KupeNo { get; init; } = "";
    public string Tur { get; init; } = "";
    public string? Grup { get; init; }

    /// <summary>Dönemin ölçüm noktaları: başlangıçta son bilinen kilo, sonda son tartım.</summary>
    public DateTime BaslangicTarihi { get; init; }
    public decimal BaslangicKilo { get; init; }
    public DateTime BitisTarihi { get; init; }
    public decimal BitisKilo { get; init; }

    public int Gun => (BitisTarihi.Date - BaslangicTarihi.Date).Days;
    public decimal Artis => BitisKilo - BaslangicKilo;

    /// <summary>Günlük canlı ağırlık artışı (kg/gün).</summary>
    public decimal GunlukArtis => Gun > 0 ? Artis / Gun : 0;

    /// <summary>Dönemde hayvana düşen yem (kg): her yemlemede gruba verilen / o günkü hayvan sayısı.</summary>
    public decimal TuketilenYemKg { get; init; }

    public decimal YemMaliyeti { get; init; }

    /// <summary>
    /// Yem dönüşüm oranı: 1 kg canlı ağırlık için harcanan yem (kg). Düşük olması iyidir.
    /// Kilo almamış ya da yem kaydı olmayan hayvanda hesaplanamaz (null).
    /// </summary>
    public decimal? YemDonusumOrani => Artis > 0 && TuketilenYemKg > 0 ? TuketilenYemKg / Artis : null;

    /// <summary>1 kg canlı ağırlık artışının yem maliyeti (TL).</summary>
    public decimal? KiloBasinaMaliyet => Artis > 0 && YemMaliyeti > 0 ? YemMaliyeti / Artis : null;
}
