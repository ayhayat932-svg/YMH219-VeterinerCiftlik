using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Veteriner asistanı: veterinerin sorusunu, çiftliğin güncel verileri ve önceki konuşmayla birlikte
/// yapay zekaya sorar; soru ve cevabı SohbetMesajlari tablosuna kaydeder.
/// </summary>
public class AsistanServisi
{
    /// <summary>Yapay zekaya bağlam olarak gönderilen önceki mesaj sayısı (konuşmanın akışı için).</summary>
    private const int GecmisMesajSayisi = 10;

    private readonly IYapayZekaServisi _yapayZeka;

    /// <summary>Ayar dosyasındaki sağlayıcıyla çalışır.</summary>
    public AsistanServisi() : this(YapayZekaFabrikasi.Olustur()) { }

    /// <summary>
    /// Hangi yapay zekanın kullanılacağı dışarıdan verilir (bağımlılık enjeksiyonu).
    /// Test ederken gerçek API yerine sahte bir uygulama verilebilir.
    /// </summary>
    public AsistanServisi(IYapayZekaServisi yapayZeka)
    {
        _yapayZeka = yapayZeka;
    }

    public string SaglayiciAdi => _yapayZeka.Ad;

    public bool Hazir => _yapayZeka.Hazir;

    public List<SohbetMesaji> Gecmis()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<SohbetMesaji>().Listele().OrderBy(s => s.Tarih).ThenBy(s => s.Id).ToList();
    }

    /// <summary>
    /// Soruyu sorar, cevabı döndürür. Soru ve cevap ancak cevap gelirse kaydedilir;
    /// hata olursa (bağlantı, anahtar...) geçmişe yarım konuşma girmez, kullanıcı tekrar dener.
    /// </summary>
    public async Task<SohbetMesaji> SorAsync(string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new IsKuraliException("Soru boş olamaz.");
        soru = soru.Trim();

        var konusma = Gecmis()
            .TakeLast(GecmisMesajSayisi)
            .Select(s => new KonusmaMesaji(s.Gonderen == MesajGonderen.Veteriner, s.Mesaj))
            .Append(new KonusmaMesaji(true, soru))
            .ToList();

        // Geçmiş, bir asistan cevabıyla başlıyorsa API kabul etmez (ilk mesaj kullanıcıdan olmalı).
        while (konusma.Count > 0 && !konusma[0].VeterinerMi)
            konusma.RemoveAt(0);

        string talimat = SistemTalimati(CiftlikBaglami.Olustur(soru));
        DateTime soruZamani = DateTime.Now;
        string cevap = await _yapayZeka.SorAsync(talimat, konusma, iptal);

        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<SohbetMesaji>();
        repo.Ekle(new SohbetMesaji { Gonderen = MesajGonderen.Veteriner, Mesaj = soru, Tarih = soruZamani });
        var asistanMesaji = new SohbetMesaji { Gonderen = MesajGonderen.Asistan, Mesaj = cevap, Tarih = DateTime.Now };
        repo.Ekle(asistanMesaji);
        isBirimi.Kaydet();
        return asistanMesaji;
    }

    public void GecmisiTemizle()
    {
        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<SohbetMesaji>();
        foreach (SohbetMesaji mesaj in repo.Bul(_ => true))
            repo.Sil(mesaj);
        isBirimi.Kaydet();
    }

    /// <summary>Modelin rolü ve kuralları + çiftlik verileri.</summary>
    internal static string SistemTalimati(string ciftlikVerileri) => $"""
        Sen bir besi çiftliğinde çalışan veterinere yardım eden bir asistansın. Çiftlikte büyükbaş ve küçükbaş
        hayvanlar var; asıl odak besi (canlı ağırlık artışı ve yem dönüşüm oranı).

        Cevaplarken:
        - Aşağıdaki çiftlik verilerine dayan ve kullandığın rakamları belirt (küpe no, tarih, kilo...).
        - Verilerde olmayan bir bilgiyi uydurma; gerekiyorsa hangi kaydın eksik olduğunu söyle.
        - Hastalıklar hakkında kesin teşhis koyma: "olası nedenler" olarak yaz ve muayene gerektiren durumları belirt.
          Son karar veterinere aittir.
        - Türkçe yaz. Cevap bir masaüstü programında düz metin olarak gösteriliyor: Markdown işaretleri
          (**, #, tablo) kullanma; liste gerekiyorsa satır başında "-" kullan.
        - Kısa ve uygulanabilir ol; veteriner daha fazlasını isterse ayrıntıya gir.

        Çiftlik verileri (programın veritabanından, soruyla birlikte otomatik hazırlandı):
        <ciftlik_verileri>
        {ciftlikVerileri}
        </ciftlik_verileri>
        """;
}
