using System.ComponentModel.DataAnnotations.Schema;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Büyükbaş dişinin tohumlanması (suni tohumlama ya da doğal aşım) ve gebelik kontrolü.
/// Gebe çıkarsa beklenen doğum tarihi, inekte ortalama gebelik süresiyle hesaplanır.
/// </summary>
public class Tohumlama : BaseEntity
{
    /// <summary>İnekte ortalama gebelik süresi (gün).</summary>
    public const int GebelikSuresiGun = 283;

    private DateTime _tarih = DateTime.Today;
    private string? _bogaSperma;
    private string? _tohumlayan;
    private DateTime? _gebelikKontrolTarihi;

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    public DateTime Tarih
    {
        get => _tarih;
        set
        {
            if (value.Date > DateTime.Today)
                throw new ArgumentException("Tohumlama tarihi ileri bir tarih olamaz.");
            _tarih = value.Date;
        }
    }

    public TohumlamaYontemi Yontem { get; set; } = TohumlamaYontemi.Suni;

    /// <summary>Kullanılan boğa ya da sperma (pipet) bilgisi.</summary>
    public string? BogaSperma
    {
        get => _bogaSperma;
        set => _bogaSperma = IstegeBagliMetin(value, "Boğa / sperma", 100);
    }

    /// <summary>Tohumlamayı yapan kişi (veteriner / teknisyen).</summary>
    public string? Tohumlayan
    {
        get => _tohumlayan;
        set => _tohumlayan = IstegeBagliMetin(value, "Tohumlayan", 100);
    }

    /// <summary>Gebelik kontrolünün yapıldığı gün. Yapılmadıysa boş.</summary>
    public DateTime? GebelikKontrolTarihi
    {
        get => _gebelikKontrolTarihi;
        set
        {
            if (value?.Date > DateTime.Today)
                throw new ArgumentException("Gebelik kontrol tarihi ileri bir tarih olamaz.");
            _gebelikKontrolTarihi = value?.Date;
        }
    }

    /// <summary>Kontrol sonucu; kontrol yapılmadıysa boş.</summary>
    public GebelikSonucu? GebelikSonucu { get; set; }

    // ---- Hesaplanan bilgiler (veritabanında saklanmaz) ----

    /// <summary>Gebe değilse boş; gebe ya da kontrol bekleniyorsa tohumlama + gebelik süresi.</summary>
    [NotMapped]
    public DateTime? BeklenenDogum =>
        GebelikSonucu == Enums.GebelikSonucu.GebeDegil ? null : Tarih.AddDays(GebelikSuresiGun);

    [NotMapped]
    public string Durum => GebelikSonucu switch
    {
        Enums.GebelikSonucu.Gebe => "Gebe",
        Enums.GebelikSonucu.GebeDegil => "Gebe değil",
        _ => "Kontrol bekleniyor"
    };

    public override string ToString() => $"{Tarih:dd.MM.yyyy} tohumlaması";
}
