namespace VeterinerCiftlik.Entities;

/// <summary>
/// Tüm tablo sınıflarının ortak atası.
/// Soyut (abstract) olduğu için tek başına nesnesi oluşturulamaz; sadece kalıtım için vardır.
/// Her tabloda tekrar eden Id ve OlusturmaTarihi alanları burada bir kez tanımlanır.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>Birincil anahtar. EF Core "Id" adını görünce otomatik olarak primary key + identity yapar.</summary>
    public int Id { get; set; }

    /// <summary>Kaydın sisteme girildiği an.</summary>
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    // ---- Alt sınıfların property doğrulamasında kullandığı ortak yardımcılar ----
    // protected: sadece bu sınıf ve ondan türeyen sınıflar erişebilir (kapsülleme).

    /// <summary>Boş olamayan metin alanları için. Baştaki/sondaki boşlukları da temizler.</summary>
    protected static string ZorunluMetin(string? deger, string alanAdi, int maksUzunluk = 100)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException($"{alanAdi} boş bırakılamaz.");

        deger = deger.Trim();
        if (deger.Length > maksUzunluk)
            throw new ArgumentException($"{alanAdi} en fazla {maksUzunluk} karakter olabilir.");

        return deger;
    }

    /// <summary>Boş bırakılabilen metin alanları için. Boşsa null döner.</summary>
    protected static string? IstegeBagliMetin(string? deger, string alanAdi, int maksUzunluk = 500)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return null;

        deger = deger.Trim();
        if (deger.Length > maksUzunluk)
            throw new ArgumentException($"{alanAdi} en fazla {maksUzunluk} karakter olabilir.");

        return deger;
    }

    /// <summary>Sıfırdan büyük olması gereken sayılar için (kilo, kapasite...).</summary>
    protected static decimal PozitifSayi(decimal deger, string alanAdi)
    {
        if (deger <= 0)
            throw new ArgumentException($"{alanAdi} sıfırdan büyük olmalıdır.");
        return deger;
    }

    /// <summary>Negatif olamayan sayılar için (stok, fiyat, süt litresi...).</summary>
    protected static decimal NegatifOlmayanSayi(decimal deger, string alanAdi)
    {
        if (deger < 0)
            throw new ArgumentException($"{alanAdi} negatif olamaz.");
        return deger;
    }
}
