using System.ComponentModel.DataAnnotations.Schema;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Entities;

/// <summary>Çiftlikteki bir hayvan ya da (kanatlılarda) bir sürü. Projenin merkez tablosu.</summary>
public class Hayvan : BaseEntity
{
    private string _kupeNo = string.Empty;
    private string? _irk;
    private DateTime? _dogumTarihi;
    private DateTime _girisTarihi = DateTime.Today;
    private decimal _girisKilosu;
    private int _adet = 1;

    /// <summary>
    /// Kaydın kimliği; anlamı kategoriye göre değişir (bkz. HayvanKategorisi.KimlikEtiketi):
    /// büyükbaş ve küçükbaşta kulak küpesi numarası, atta adı, kanatlıda sürü adı (ör. "Kümes 1").
    /// Hepsi benzersizdir (DbContext'te unique index). Küpe numaraları serviste büyük harfe çevrilir.
    /// </summary>
    public string KupeNo
    {
        get => _kupeNo;
        set => _kupeNo = ZorunluMetin(value, "Küpe no / ad", 30);
    }

    /// <summary>
    /// Kayıttaki hayvan sayısı. Tek hayvanda 1; kanatlılar tek tek değil sürü olarak kaydedildiği için
    /// sürüdeki hayvan sayısıdır. Sürüde ölüm ya da satış oldukça azaltılır.
    /// Sürünün kiloları (giriş kilosu, tartımlar) hayvan başı ortalamadır.
    /// </summary>
    public int Adet
    {
        get => _adet;
        set => _adet = value >= 1 ? value : throw new ArgumentException("Adet en az 1 olmalıdır.");
    }

    public string? Irk
    {
        get => _irk;
        set => _irk = IstegeBagliMetin(value, "Irk", 50);
    }

    public Cinsiyet Cinsiyet { get; set; }

    /// <summary>Dışarıdan alınan hayvanlarda doğum tarihi bilinmeyebilir.</summary>
    public DateTime? DogumTarihi
    {
        get => _dogumTarihi;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Doğum tarihi ileri bir tarih olamaz.");
            _dogumTarihi = value;
        }
    }

    /// <summary>Hayvanın çiftliğe geldiği (ya da doğduğu) gün.</summary>
    public DateTime GirisTarihi
    {
        get => _girisTarihi;
        set
        {
            if (value > DateTime.Today)
                throw new ArgumentException("Giriş tarihi ileri bir tarih olamaz.");
            _girisTarihi = value;
        }
    }

    /// <summary>Çiftliğe girişteki canlı ağırlık (kg). Besi hesaplarının başlangıç noktası.</summary>
    public decimal GirisKilosu
    {
        get => _girisKilosu;
        set => _girisKilosu = PozitifSayi(value, "Giriş kilosu");
    }

    public HayvanDurumu Durum { get; set; } = HayvanDurumu.Aktif;

    // ---- İlişkiler ----

    public int HayvanTuruId { get; set; }
    public HayvanTuru HayvanTuru { get; set; } = null!;

    /// <summary>Hayvanın şu an bulunduğu grup. Geçmiş gruplar GrupGecmisleri'nde.</summary>
    public int? GrupId { get; set; }
    public Grup? Grup { get; set; }

    /// <summary>
    /// Kendine referans (self-reference): annesi de bir Hayvan kaydıdır.
    /// Dışarıdan alınan hayvanlarda anne bilinmediği için null olabilir.
    /// </summary>
    public int? AnneId { get; set; }
    public Hayvan? Anne { get; set; }
    public ICollection<Hayvan> Yavrular { get; set; } = new List<Hayvan>();

    public ICollection<GrupGecmisi> GrupGecmisleri { get; set; } = new List<GrupGecmisi>();
    public ICollection<Tartim> Tartimlar { get; set; } = new List<Tartim>();
    public ICollection<Laktasyon> Laktasyonlar { get; set; } = new List<Laktasyon>();
    public ICollection<Tohumlama> Tohumlamalar { get; set; } = new List<Tohumlama>();
    public ICollection<SutKaydi> SutKayitlari { get; set; } = new List<SutKaydi>();
    public ICollection<SaglikKaydi> SaglikKayitlari { get; set; } = new List<SaglikKaydi>();
    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Uyari> Uyarilar { get; set; } = new List<Uyari>();
    public ICollection<AIRapor> AIRaporlari { get; set; } = new List<AIRapor>();

    // ---- Hesaplanan özellikler ----
    // [NotMapped]: veritabanında sütunu yoktur, her seferinde diğer alanlardan hesaplanır.

    /// <summary>Doğum tarihi biliniyorsa ay cinsinden yaş.</summary>
    [NotMapped]
    public int? YasAy => DogumTarihi is null
        ? null
        : (DateTime.Today.Year - DogumTarihi.Value.Year) * 12 + DateTime.Today.Month - DogumTarihi.Value.Month
          - (DateTime.Today.Day < DogumTarihi.Value.Day ? 1 : 0); // Son ay henüz dolmadıysa sayma.

    public override string ToString() => KupeNo;
}
