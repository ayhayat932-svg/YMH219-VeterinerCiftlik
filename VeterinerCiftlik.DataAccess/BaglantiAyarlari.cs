using Microsoft.Extensions.Configuration;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// Bağlantı dizesini repoya girmeyen appsettings.json dosyasından okur.
/// Böylece veritabanı adresi koda gömülmez; her geliştirici kendi dosyasını kullanır.
/// Dosya yoksa (ör. hazır paketten çalıştırılınca) bilgisayardaki LocalDB varsayılan olarak kullanılır;
/// yapay zeka ve e-posta ayarları da olmadığı için o özellikler kapalı kalır.
/// </summary>
public static class BaglantiAyarlari
{
    private const string AyarDosyasi = "appsettings.json";
    private const string BaglantiAdi = "VeterinerCiftlik";

    /// <summary>appsettings.json yoksa kullanılan bağlantı: SQL Server LocalDB üzerinde VeterinerCiftlik veritabanı.</summary>
    public const string VarsayilanBaglanti =
        @"Server=(localdb)\MSSQLLocalDB;Database=VeterinerCiftlik;Trusted_Connection=True;TrustServerCertificate=True";

    // Lazy: ayar dosyası ilk ihtiyaç duyulduğunda bir kez okunur, sonra hafızada tutulur.
    private static readonly Lazy<IConfiguration> _ayarlar = new(AyarlariYukle);

    public static IConfiguration Ayarlar => _ayarlar.Value;

    public static string BaglantiDizesi
    {
        get
        {
            string? deger = Ayarlar.GetConnectionString(BaglantiAdi);
            return string.IsNullOrWhiteSpace(deger) ? VarsayilanBaglanti : deger;
        }
    }

    private static IConfiguration AyarlariYukle()
    {
        // Uygulama çalışırken dosya exe'nin yanındadır (bin klasörü).
        // Migration komutları çalışırken ise proje klasöründe aranır.
        string[] adaylar = { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };

        string? klasor = adaylar.FirstOrDefault(k => File.Exists(Path.Combine(k, AyarDosyasi)));
        if (klasor is null)
            return new ConfigurationBuilder().Build(); // Boş ayar: varsayılan bağlantı kullanılır.

        return new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile(AyarDosyasi, optional: false)
            .Build();
    }
}
