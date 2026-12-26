using System.Security.Cryptography;
using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Sağlık verilerine (sağlık kaydı, aşı, tohumlama, aşı programı) sadece veteriner hekim müdahale edebilir;
/// çiftçi bu verileri sadece görüntüler. Veteriner şifresiyle giriş yapılınca program kapanana ya da
/// "Kilitle" denene kadar veteriner modunda kalır.
/// Şifrenin kendisi saklanmaz: PBKDF2 (SHA-256, tuzlu) özeti Ayarlar tablosunda tutulur.
/// </summary>
public static class VeterinerYetkisi
{
    private const string SifreAnahtari = "VeterinerSifresi";
    private const int Tekrar = 100_000;
    public const int EnAzUzunluk = 4;

    /// <summary>Art arda bu kadar yanlış şifreden sonra <see cref="BeklemeSuresi"/> boyunca giriş denenemez.</summary>
    public const int EnFazlaHataliDeneme = 5;
    public static readonly TimeSpan BeklemeSuresi = TimeSpan.FromSeconds(30);

    private static int _hataliDeneme;
    private static DateTime _bekleBitis = DateTime.MinValue;

    /// <summary>Şu an veteriner modunda mı?</summary>
    public static bool VeterinerMi { get; private set; }

    /// <summary>Giriş / kilitleme olunca açık ekranlar kilit durumunu güncellesin diye.</summary>
    public static event EventHandler? Degisti;

    /// <summary>Veteriner şifresi daha önce belirlenmiş mi? (İlk kullanımda belirlenir.)</summary>
    public static bool SifreBelirlendi()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Ayar>().VarMi(a => a.Anahtar == SifreAnahtari);
    }

    public static void GirisYap(string? sifre)
    {
        SifreyiKontrolEt(sifre);
        DurumuDegistir(true);
    }

    /// <summary>Şifre yanlışsa hata fırlatır. Hatalı denemeler sayılır; giriş ve şifre değiştirme aynı sayacı kullanır.</summary>
    private static void SifreyiKontrolEt(string? sifre)
    {
        TimeSpan kalan = _bekleBitis - DateTime.UtcNow;
        if (kalan > TimeSpan.Zero)
            throw new IsKuraliException($"Çok fazla hatalı deneme. {Math.Ceiling(kalan.TotalSeconds)} saniye sonra tekrar deneyin.");

        string? ozet;
        using (var isBirimi = new IsBirimi())
            ozet = isBirimi.Repo<Ayar>().Bul(a => a.Anahtar == SifreAnahtari).FirstOrDefault()?.Deger;
        if (ozet is null)
            throw new IsKuraliException("Veteriner şifresi henüz belirlenmemiş.");

        if (string.IsNullOrEmpty(sifre) || !Dogrula(sifre, ozet))
        {
            if (++_hataliDeneme >= EnFazlaHataliDeneme)
            {
                _hataliDeneme = 0;
                _bekleBitis = DateTime.UtcNow + BeklemeSuresi;
                throw new IsKuraliException($"Şifre yanlış. Çok fazla hatalı deneme: {BeklemeSuresi.TotalSeconds:0} saniye bekleyin.");
            }
            throw new IsKuraliException("Şifre yanlış.");
        }

        _hataliDeneme = 0;
    }

    public static void Kilitle() => DurumuDegistir(false);

    /// <summary>İlk kullanımda şifreyi belirler ve veteriner modunu açar.</summary>
    public static void SifreBelirle(string? yeni, string? tekrar)
    {
        if (SifreBelirlendi())
            throw new IsKuraliException("Veteriner şifresi zaten belirlenmiş.");
        YeniSifreyiKaydet(yeni, tekrar);
        DurumuDegistir(true);
    }

    /// <summary>
    /// Mevcut şifreyi bilen kişi şifreyi değiştirir; önceden giriş yapmış olması gerekmez.
    /// Kilit durumu değişmez: kilitliyse kilitli kalır.
    /// </summary>
    public static void SifreDegistir(string? mevcut, string? yeni, string? tekrar)
    {
        SifreyiKontrolEt(mevcut);
        YeniSifreyiKaydet(yeni, tekrar);
    }

    private static void YeniSifreyiKaydet(string? yeni, string? tekrar)
    {
        if (string.IsNullOrWhiteSpace(yeni) || yeni.Length < EnAzUzunluk)
            throw new IsKuraliException($"Şifre en az {EnAzUzunluk} karakter olmalıdır.");
        if (yeni.Length > 100)
            throw new IsKuraliException("Şifre en fazla 100 karakter olabilir.");
        if (yeni != tekrar)
            throw new IsKuraliException("Yeni şifreler aynı değil.");

        using var isBirimi = new IsBirimi();
        Ayar? kayit = isBirimi.Repo<Ayar>().Bul(a => a.Anahtar == SifreAnahtari).FirstOrDefault();
        if (kayit is null)
            isBirimi.Repo<Ayar>().Ekle(new Ayar { Anahtar = SifreAnahtari, Deger = Ozetle(yeni) });
        else
            kayit.Deger = Ozetle(yeni);
        isBirimi.Kaydet();
    }

    /// <summary>Sağlık verisini değiştiren servisler kaydetmeden / silmeden önce çağırır.</summary>
    internal static void Gerektir()
    {
        if (!VeterinerMi)
            throw new IsKuraliException("Sağlık verilerini sadece veteriner hekim değiştirebilir. Önce veteriner girişi yapın.");
    }

    private static void DurumuDegistir(bool veteriner)
    {
        bool degisti = VeterinerMi != veteriner;
        VeterinerMi = veteriner;
        if (degisti)
            Degisti?.Invoke(null, EventArgs.Empty);
    }

    // ---- Şifre özeti: "pbkdf2-sha256$tekrar$tuz$özet" ----

    internal static string Ozetle(string sifre)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Tekrar}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(ozet)}";
    }

    internal static bool Dogrula(string sifre, string kayitli)
    {
        string[] p = kayitli.Split('$');
        if (p.Length != 4 || p[0] != "pbkdf2-sha256" || !int.TryParse(p[1], out int tekrar))
            return false;
        byte[] tuz = Convert.FromBase64String(p[2]);
        byte[] beklenen = Convert.FromBase64String(p[3]);
        byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, tekrar, HashAlgorithmName.SHA256, beklenen.Length);
        return CryptographicOperations.FixedTimeEquals(ozet, beklenen); // Süre farkından şifre tahmin edilemesin.
    }
}