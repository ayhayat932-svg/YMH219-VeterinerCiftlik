using Microsoft.EntityFrameworkCore;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// Program açılırken veritabanını hazırlar: hiç yoksa oluşturur, eksik migration'ları uygular.
/// Böylece başka bir bilgisayarda "dotnet ef database update" komutunu çalıştırmak gerekmez.
/// </summary>
public static class VeritabaniKurulumu
{
    /// <returns>Uygulanan migration sayısı (0: veritabanı zaten güncel).</returns>
    public static int Hazirla()
    {
        using var db = new VeterinerCiftlikContext();
        int bekleyen = db.Database.GetPendingMigrations().Count();
        if (bekleyen > 0)
            db.Database.Migrate();
        return bekleyen;
    }
}