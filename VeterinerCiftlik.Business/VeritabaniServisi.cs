using VeterinerCiftlik.DataAccess;

namespace VeterinerCiftlik.Business;

/// <summary>Arayüzün veri erişim katmanını doğrudan görmemesi için veritabanı kurulumunu iş katmanı üzerinden sunar.</summary>
public static class VeritabaniServisi
{
    /// <summary>Veritabanı yoksa oluşturur, varsa eksik güncellemeleri uygular. Uygulanan güncelleme sayısını döner.</summary>
    public static int Hazirla() => VeritabaniKurulumu.Hazirla();
}