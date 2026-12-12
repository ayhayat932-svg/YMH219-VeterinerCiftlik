namespace VeterinerCiftlik.Business;

/// <summary>
/// Yapay zeka sağlayıcısının sözleşmesi. Program sadece bu arayüzü bilir;
/// Claude, Gemini ya da "kapalı" uygulaması birbirinin yerine geçebilir (çok biçimlilik).
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>Sağlayıcının adı (ekranda gösterilir), ör. "Claude (claude-opus-5-5)".</summary>
    string Ad { get; }

    /// <summary>API anahtarı tanımlı ve servis kullanılabilir mi?</summary>
    bool Hazir { get; }

    /// <summary>
    /// Sistem talimatı ve konuşma geçmişiyle bir soru sorar, cevabın metnini döndürür.
    /// Hata durumunda kullanıcıya gösterilebilecek mesajla IsKuraliException fırlatır.
    /// </summary>
    /// <param name="sistemTalimati">Modelin rolü, kuralları ve çiftlik verileri.</param>
    /// <param name="konusma">Eskiden yeniye mesajlar; son mesaj veterinerin sorusudur.</param>
    Task<string> SorAsync(string sistemTalimati, IReadOnlyList<KonusmaMesaji> konusma, CancellationToken iptal = default);
}

/// <summary>Konuşmadaki tek bir mesaj (sağlayıcıdan bağımsız).</summary>
/// <param name="VeterinerMi">true: veterinerin yazdığı; false: asistanın cevabı.</param>
public record KonusmaMesaji(bool VeterinerMi, string Metin);
