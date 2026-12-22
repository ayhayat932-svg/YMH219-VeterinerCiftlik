using Microsoft.Extensions.Configuration;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// Bağlantı dizesini repoya girmeyen appsettings.json dosyasından okur.
/// Böylece veritabanı adresi koda gömülmez; her geliştirici kendi dosyasını kullanır.
/// </summary>
public static class BaglantiAyarlari
{
    private const string AyarDosyasi = "appsettings.json";
    private const string BaglantiAdi = "VeterinerCiftlik";

    // Lazy: ayar dosyası ilk ihtiyaç duyulduğunda bir kez okunur, sonra hafızada tutulur.
    private static readonly Lazy<IConfiguration> _ayarlar = new(AyarlariYukle);

    public static IConfiguration Ayarlar => _ayarlar.Value;

    public static string BaglantiDizesi
    {
        get
        {
            string? deger = Ayarlar.GetConnectionString(BaglantiAdi);
            if (string.IsNullOrWhiteSpace(deger))
                throw new InvalidOperationException(
                    $"Veritabanı bağlantısı tanımlı değil. appsettings.ornek.json dosyasını {AyarDosyasi} adıyla kopyalayın ve " +
                    $"\"ConnectionStrings\" bölümündeki \"{BaglantiAdi}\" satırına bağlantı dizesini yazın (README, Kurulum).");
            return deger;
        }
    }

    private static IConfiguration AyarlariYukle()
    {
        // Uygulama çalışırken dosya exe'nin yanındadır (bin klasörü).
        // Migration komutları çalışırken ise proje klasöründe aranır.
        string[] adaylar = { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };

        string? klasor = adaylar.FirstOrDefault(k => File.Exists(Path.Combine(k, AyarDosyasi)));
        if (klasor is null)
            return new ConfigurationBuilder().Build(); // Boş ayar: bağlantı istendiğinde açıklayıcı hata verilir.

        return new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile(AyarDosyasi, optional: false)
            .Build();
    }
}
