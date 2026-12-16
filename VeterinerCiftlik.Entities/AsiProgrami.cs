namespace VeterinerCiftlik.Entities;

/// <summary>
/// Bir hayvan türü için düzenli yapılan aşı ve tekrar aralığı (ör. Sığır – Şap – 180 günde bir).
/// Hayvanın bir sonraki aşı tarihi = o aşının son yapıldığı tarih (hiç yapılmadıysa çiftliğe giriş tarihi) + tekrar aralığı.
/// </summary>
public class AsiProgrami : BaseEntity
{
    private string _asiAdi = string.Empty;
    private int _tekrarGun = 180;

    public int HayvanTuruId { get; set; }
    public HayvanTuru HayvanTuru { get; set; } = null!;

    /// <summary>Aşı kayıtlarındaki adla eşleştirilir (büyük / küçük harf fark etmez).</summary>
    public string AsiAdi
    {
        get => _asiAdi;
        set => _asiAdi = ZorunluMetin(value, "Aşı adı", 100);
    }

    /// <summary>Aşının kaç günde bir tekrarlandığı (1 – 1095 gün).</summary>
    public int TekrarGun
    {
        get => _tekrarGun;
        set
        {
            if (value is < 1 or > 1095)
                throw new ArgumentException("Tekrar aralığı 1 ile 1095 gün (3 yıl) arasında olmalıdır.");
            _tekrarGun = value;
        }
    }

    public override string ToString() => $"{AsiAdi} ({TekrarGun} günde bir)";
}