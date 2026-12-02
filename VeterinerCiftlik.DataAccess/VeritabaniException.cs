namespace VeterinerCiftlik.DataAccess;

public enum VeritabaniHataTuru
{
    Diger,

    /// <summary>Benzersiz olması gereken değer zaten var (ör. aynı küpe numarası).</summary>
    BenzersizlikIhlali,

    /// <summary>Foreign key ihlali: bağlı kaydı olan satır silinmek istendi ya da olmayan bir kayda bağlanıldı.</summary>
    IliskiIhlali
}

/// <summary>Veritabanının reddettiği kayıt işlemleri için özel istisna sınıfı.</summary>
public class VeritabaniException : Exception
{
    public VeritabaniHataTuru Tur { get; }

    public VeritabaniException(VeritabaniHataTuru tur, string mesaj, Exception icHata)
        : base(mesaj, icHata)
    {
        Tur = tur;
    }
}
