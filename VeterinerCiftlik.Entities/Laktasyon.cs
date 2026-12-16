using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerCiftlik.Entities;

/// <summary>
/// Laktasyon: doğumdan sonra hayvanın sağıldığı dönem (inekte ~305 gün). Biter, hayvan "kuru döneme" girer
/// (doğuma kadar sağılmadan dinlendirilir), sonraki doğumla yeni laktasyon başlar.
/// Bir laktasyonun çok sayıda günlük süt kaydı vardır (bire-çok ilişki).
/// </summary>
public class Laktasyon : BaseEntity
{
    private int _no = 1;
    private DateTime _baslangic = DateTime.Today;
    private DateTime? _bitis;
    private int? _kuruDonemGun;

    public int HayvanId { get; set; }
    public Hayvan Hayvan { get; set; } = null!;

    /// <summary>Kaçıncı laktasyon (hayvanın kaçıncı doğumundan sonraki sağım dönemi).</summary>
    public int No
    {
        get => _no;
        set
        {
            if (value < 1 || value > 20)
                throw new ArgumentException("Kaçıncı laktasyon 1 ile 20 arasında olmalıdır.");
            _no = value;
        }
    }

    /// <summary>Laktasyon başlangıcı (genelde doğum tarihi).</summary>
    public DateTime Baslangic
    {
        get => _baslangic;
        set
        {
            if (value.Date > DateTime.Today)
                throw new ArgumentException("Laktasyon başlangıcı ileri bir tarih olamaz.");
            _baslangic = value.Date;
        }
    }

    /// <summary>Laktasyon bitişi (sağımın kesildiği gün). Boşsa laktasyon devam ediyor.</summary>
    public DateTime? Bitis
    {
        get => _bitis;
        set
        {
            if (value?.Date > DateTime.Today)
                throw new ArgumentException("Laktasyon bitişi ileri bir tarih olamaz.");
            _bitis = value?.Date;
        }
    }

    /// <summary>Kuru dönem (gün): laktasyon bittikten sonra, sonraki doğuma kadar sağılmadan geçen süre.</summary>
    public int? KuruDonemGun
    {
        get => _kuruDonemGun;
        set
        {
            if (value is < 0 or > 365)
                throw new ArgumentException("Kuru dönem 0 ile 365 gün arasında olmalıdır.");
            _kuruDonemGun = value;
        }
    }

    public ICollection<SutKaydi> SutKayitlari { get; set; } = new List<SutKaydi>();

    // ---- Hesaplanan bilgiler (veritabanında saklanmaz) ----

    [NotMapped]
    public bool DevamEdiyor => Bitis is null;

    /// <summary>Sağım süresi (gün): başlangıçtan bitişe, sürüyorsa bugüne.</summary>
    [NotMapped]
    public int SagimGunu => ((Bitis ?? DateTime.Today) - Baslangic).Days + 1;

    /// <summary>Bu laktasyonun ortalama günlük verimi (lt); servis süt kayıtlarından hesaplar.</summary>
    [NotMapped]
    public decimal? OrtalamaGunlukVerim { get; set; }

    /// <summary>Bu laktasyonda toplam sağılan süt (lt); servis hesaplar.</summary>
    [NotMapped]
    public decimal ToplamSut { get; set; }

    /// <summary>Verilen gün bu laktasyonun içinde mi (sağım sürüyor muydu)?</summary>
    public bool TarihiKapsarMi(DateTime tarih) =>
        tarih.Date >= Baslangic && (Bitis is null || tarih.Date <= Bitis.Value);

    public override string ToString() => $"{No}. laktasyon";
}
