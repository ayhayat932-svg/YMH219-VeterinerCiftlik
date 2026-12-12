namespace VeterinerCiftlik.Business;

/// <summary>
/// API anahtarı tanımlı değilken kullanılan "boş" uygulama (Null Object deseni).
/// Programın geri kalanı yapay zeka yokmuş gibi özel durum kontrolü yazmak zorunda kalmaz:
/// her yerde aynı arayüz çağrılır, bu uygulama sadece anlaşılır bir mesaj verir.
/// </summary>
public class YapayZekaKapali : IYapayZekaServisi
{
    public string Ad => "Yapay zeka kapalı";

    public bool Hazir => false;

    public Task<string> SorAsync(string sistemTalimati, IReadOnlyList<KonusmaMesaji> konusma, CancellationToken iptal = default) =>
        throw new IsKuraliException(
            "Yapay zeka API anahtarı tanımlı değil. Anahtarı VeterinerCiftlik.UI\\appsettings.json dosyasındaki " +
            "\"YapayZeka\" bölümüne yazın (README > Yapay zeka kurulumu).");
}
