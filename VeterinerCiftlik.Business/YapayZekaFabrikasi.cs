using Microsoft.Extensions.Configuration;
using VeterinerCiftlik.DataAccess;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Ayar dosyasına bakarak hangi yapay zeka uygulamasının kullanılacağına karar verir (Factory deseni).
/// API anahtarı repoya girmeyen appsettings.json'dan okunur, koda asla yazılmaz.
/// </summary>
public static class YapayZekaFabrikasi
{
    /// <summary>
    /// appsettings.json:
    /// "YapayZeka": { "Saglayici": "Claude", "ApiAnahtari": "...", "Model": "claude-opus-5-5" }
    /// </summary>
    public static IYapayZekaServisi Olustur()
    {
        IConfigurationSection ayar;
        try
        {
            ayar = BaglantiAyarlari.Ayarlar.GetSection("YapayZeka");
        }
        catch (FileNotFoundException)
        {
            return new YapayZekaKapali();
        }

        string? anahtar = ayar["ApiAnahtari"];
        if (string.IsNullOrWhiteSpace(anahtar))
            return new YapayZekaKapali();

        return (ayar["Saglayici"] ?? "Claude").Trim().ToLowerInvariant() switch
        {
            "claude" => new ClaudeYapayZekaServisi(anahtar.Trim(), ayar["Model"]),
            // Gemini eklenecekse: "gemini" => new GeminiYapayZekaServisi(anahtar, ayar["Model"]),
            _ => new YapayZekaKapali()
        };
    }
}
