using Microsoft.EntityFrameworkCore;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// Veritabanının C# tarafındaki karşılığı.
/// Her DbSet bir tabloyu temsil eder; tablo adı DbSet'in adıdır.
/// </summary>
public class VeterinerCiftlikContext : DbContext
{
    // ---- Temel ----
    public DbSet<HayvanTuru> HayvanTurleri => Set<HayvanTuru>();
    public DbSet<Padok> Padoklar => Set<Padok>();
    public DbSet<Grup> Gruplar => Set<Grup>();
    public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
    public DbSet<GrupGecmisi> GrupGecmisleri => Set<GrupGecmisi>();

    // ---- Besi ----
    public DbSet<Yem> Yemler => Set<Yem>();
    public DbSet<Rasyon> Rasyonlar => Set<Rasyon>();
    public DbSet<RasyonDetay> RasyonDetaylari => Set<RasyonDetay>();
    public DbSet<YemlemeKaydi> YemlemeKayitlari => Set<YemlemeKaydi>();
    public DbSet<Tartim> Tartimlar => Set<Tartim>();

    // ---- Süt ----
    public DbSet<Laktasyon> Laktasyonlar => Set<Laktasyon>();
    public DbSet<SutKaydi> SutKayitlari => Set<SutKaydi>();

    // ---- Sağlık ----
    public DbSet<SaglikKaydi> SaglikKayitlari => Set<SaglikKaydi>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Tohumlama> Tohumlamalar => Set<Tohumlama>();
    public DbSet<AsiProgrami> AsiProgramlari => Set<AsiProgrami>();
    public DbSet<Ayar> Ayarlar => Set<Ayar>();
    public DbSet<AsiHatirlatmasi> AsiHatirlatmalari => Set<AsiHatirlatmasi>();
    public DbSet<AsiHatirlatmaKalemi> AsiHatirlatmaKalemleri => Set<AsiHatirlatmaKalemi>();

    // ---- Yapay zeka ----
    public DbSet<Uyari> Uyarilar => Set<Uyari>();
    public DbSet<AIRapor> AIRaporlari => Set<AIRapor>();
    public DbSet<SohbetMesaji> SohbetMesajlari => Set<SohbetMesaji>();

    /// <summary>Hangi veritabanına bağlanılacağını söyler. Adres ayar dosyasından gelir.</summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(BaglantiAyarlari.BaglantiDizesi);
    }

    /// <summary>Tüm modele uygulanan genel kurallar.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Kilo, fiyat, litre gibi tüm decimal alanlar: toplam 18 basamak, virgülden sonra 2.
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    /// <summary>
    /// Fluent API: sınıflardan otomatik çıkarılamayan tablo kuralları burada tanımlanır.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Hayvan ----
        modelBuilder.Entity<Hayvan>(e =>
        {
            e.Property(h => h.KupeNo).HasMaxLength(30);
            e.HasIndex(h => h.KupeNo).IsUnique(); // Aynı küpe no / at adı / sürü adı iki kez girilemez.
            e.Property(h => h.Irk).HasMaxLength(50);

            // Kendine referans: bir annenin birden çok yavrusu olabilir.
            e.HasOne(h => h.Anne)
             .WithMany(h => h.Yavrular)
             .HasForeignKey(h => h.AnneId);
        });

        // ---- Ad alanlarının uzunlukları (entity'lerdeki doğrulamayla aynı) ----
        modelBuilder.Entity<HayvanTuru>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Padok>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Grup>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Yem>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Rasyon>().Property(x => x.Ad).HasMaxLength(50);
        modelBuilder.Entity<Rasyon>().Property(x => x.Aciklama).HasMaxLength(500);
        modelBuilder.Entity<AsiKaydi>().Property(x => x.AsiAdi).HasMaxLength(100);
        modelBuilder.Entity<SaglikKaydi>().Property(x => x.Teshis).HasMaxLength(500);
        modelBuilder.Entity<Uyari>().Property(x => x.Mesaj).HasMaxLength(500);
        modelBuilder.Entity<Tohumlama>().Property(x => x.BogaSperma).HasMaxLength(100);
        modelBuilder.Entity<Tohumlama>().Property(x => x.Tohumlayan).HasMaxLength(100);

        // Aynı tür adı ve yem adı iki kez girilmesin.
        modelBuilder.Entity<HayvanTuru>().HasIndex(x => x.Ad).IsUnique();
        modelBuilder.Entity<Yem>().HasIndex(x => x.Ad).IsUnique();

        // Bir hayvanın aynı numaralı iki laktasyonu olamaz (ör. iki tane "2. laktasyon").
        modelBuilder.Entity<Laktasyon>().HasIndex(x => new { x.HayvanId, x.No }).IsUnique();

        // Aşı programı ve hatırlatmaları: bir türde aynı aşı iki kez programlanmaz,
        // aynı hayvanın aynı aşısı aynı tarih için iki kez hatırlatılmaz.
        modelBuilder.Entity<AsiProgrami>().Property(x => x.AsiAdi).HasMaxLength(100);
        modelBuilder.Entity<AsiProgrami>().HasIndex(x => new { x.HayvanTuruId, x.AsiAdi }).IsUnique();
        modelBuilder.Entity<AsiHatirlatmasi>().Property(x => x.CiftciMesaji).HasMaxLength(4000);
        modelBuilder.Entity<AsiHatirlatmasi>().Property(x => x.VeterinerMesaji).HasMaxLength(4000);
        modelBuilder.Entity<AsiHatirlatmasi>().Property(x => x.EpostaDurumu).HasMaxLength(500);
        modelBuilder.Entity<AsiHatirlatmaKalemi>().Property(x => x.AsiAdi).HasMaxLength(100);
        modelBuilder.Entity<AsiHatirlatmaKalemi>().HasIndex(x => new { x.HayvanId, x.AsiAdi, x.PlanlananTarih }).IsUnique();

        modelBuilder.Entity<Ayar>().Property(x => x.Anahtar).HasMaxLength(100);
        modelBuilder.Entity<Ayar>().Property(x => x.Deger).HasMaxLength(500);
        modelBuilder.Entity<Ayar>().HasIndex(x => x.Anahtar).IsUnique();

        // ---- Başlangıç verisi (seed) ----
        // Migration ile birlikte eklenir. Tarih sabit olmalı: DateTime.Now yazılsaydı
        // EF Core her seferinde "veri değişti" sanıp yeni migration isterdi.
        var kurulumTarihi = new DateTime(2026, 12, 1);
        modelBuilder.Entity<HayvanTuru>().HasData(
            new HayvanTuru { Id = 1, Ad = "Sığır", Kategori = HayvanKategorisi.Buyukbas, OlusturmaTarihi = kurulumTarihi },
            new HayvanTuru { Id = 2, Ad = "Koyun", Kategori = HayvanKategorisi.Kucukbas, OlusturmaTarihi = kurulumTarihi },
            new HayvanTuru { Id = 3, Ad = "Keçi", Kategori = HayvanKategorisi.Kucukbas, OlusturmaTarihi = kurulumTarihi });

        // ---- Silme davranışı ----
        // Varsayılan "Cascade" bir kaydı silince ona bağlı tüm kayıtları da siler
        // (ör. bir türü silmek, o türdeki tüm hayvanları ve tartımlarını silerdi).
        // Bunun yerine "Restrict": bağlı kaydı olan bir satır silinemez, veritabanı hata verir.
        // Kullanıcıya anlamlı mesajı Business katmanı gösterecek.
        foreach (var iliski in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            iliski.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
