namespace VeterinerCiftlik.Business;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde fırlatılır. Mesajı doğrudan kullanıcıya gösterilebilir.
/// Ekranlar bunu beklenmeyen hatalardan (bağlantı kopması gibi) ayırt edebilir.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }

    public IsKuraliException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
