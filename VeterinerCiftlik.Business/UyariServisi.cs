using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Uyarı kurallarını çalıştırır, üretilen uyarıları kaydeder ve listeler.
/// Tespiti kurallar yapar; yapay zeka sadece uyarılara açıklama (olası neden, ne kontrol edilmeli) ekler.
/// </summary>
public class UyariServisi
{
    /// <summary>Bir istekte yorumlanan en fazla uyarı sayısı (istek uzunluğu ve kota için).</summary>
    private const int YorumBasinaEnFazlaUyari = 15;

    private readonly IYapayZekaServisi _yapayZeka;

    public UyariServisi() : this(YapayZekaFabrikasi.Olustur()) { }

    /// <summary>Test ederken sahte yapay zeka verilebilir (bağımlılık enjeksiyonu).</summary>
    public UyariServisi(IYapayZekaServisi yapayZeka)
    {
        _yapayZeka = yapayZeka;
    }

    public bool YapayZekaHazir => _yapayZeka.Hazir;

    /// <summary>
    /// Çalışan kurallar. Hepsi UyariKurali türünde tutulur; servis hangisinin hangisi olduğunu bilmez,
    /// sadece Denetle'yi çağırır. Yeni kural eklemek = bu listeye bir satır.
    /// </summary>
    public static IReadOnlyList<UyariKurali> Kurallar { get; } = new List<UyariKurali>
    {
        new KiloKaybiKurali(),
        new DusukVerimKurali(),
        new AsiGecikmesiKurali(),
        new YemlemeEksikKurali(),
        new SutDususuKurali()
    };

    /// <summary>
    /// Bütün kuralları çalıştırır ve yeni uyarıları kaydeder. Eklenen uyarı sayısını döndürür.
    /// Her açılışta aynı uyarı tekrar tekrar oluşmasın diye iki durumda yenisi eklenmez:
    /// - aynı konuda okunmamış bir uyarı zaten varsa,
    /// - birebir aynı uyarı daha önce üretilip okunduysa (durum değişmemiş demektir).
    /// Durum değişirse (ör. kilo daha da düştü) mesaj da değişir ve yeni uyarı oluşur.
    /// </summary>
    public int KurallariCalistir()
    {
        UyariVerisi veri = VerileriOku();
        List<Uyari> bulunanlar = Kurallar.SelectMany(k => k.Denetle(veri)).ToList();

        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        List<Uyari> mevcutlar = repo.Listele();
        var acikKonular = mevcutlar.Where(u => !u.OkunduMu).Select(Konu).ToHashSet();
        var gorulenler = mevcutlar.Select(Tamami).ToHashSet();

        int eklenen = 0;
        foreach (Uyari uyari in bulunanlar)
        {
            if (gorulenler.Contains(Tamami(uyari)) || !acikKonular.Add(Konu(uyari)))
                continue;

            repo.Ekle(uyari);
            eklenen++;
        }

        isBirimi.Kaydet();
        return eklenen;
    }

    /// <summary>
    /// Okunmamış ve henüz yorumu olmayan uyarılara yapay zekadan açıklama ister (tek istekte, toplu).
    /// Yapay zeka kapalıysa hiçbir şey yapmaz. Yorumlanan uyarı sayısını döndürür.
    /// </summary>
    public async Task<int> YorumlariOlusturAsync(CancellationToken iptal = default)
    {
        if (!_yapayZeka.Hazir)
            return 0;

        List<Uyari> bekleyenler = Listele(false)
            .Where(u => u.AIYorumu is null)
            .Take(YorumBasinaEnFazlaUyari)
            .ToList();
        if (bekleyenler.Count == 0)
            return 0;

        // Uyarı mesajlarında geçen küpe numaralarının ayrıntılı geçmişi de bağlama eklenir.
        string baglam = CiftlikBaglami.Olustur(string.Join(" ", bekleyenler.Select(u => u.Mesaj)));
        string liste = string.Join("\n", bekleyenler.Select(u => $"[{u.Id}] {u.Tur} / {u.OnemDerecesi}: {u.Mesaj}"));
        string istek = $$"""
            Aşağıdaki uyarıları program kurallarla tespit etti. Her biri için 2-4 cümlelik bir açıklama yaz:
            çiftlik verilerine dayanarak olası nedenler ve veterinerin neyi kontrol etmesi gerektiği.
            Kesin teşhis koyma. Yorumu düz metin yaz (Markdown kullanma).

            Uyarılar:
            {{liste}}

            Cevabı sadece şu biçimde JSON olarak ver, başka hiçbir şey yazma:
            {"yorumlar": [{"id": 12, "yorum": "..."}]}
            """;

        string cevap = await _yapayZeka.SorAsync(AsistanServisi.SistemTalimati(baglam), [new KonusmaMesaji(true, istek)], iptal);

        var yorumlar = new Dictionary<int, string>();
        foreach (var oge in YapayZekaJson.Oku(cevap)["yorumlar"]?.AsArray() ?? [])
        {
            if (oge?["id"]?.GetValue<int>() is int id && oge["yorum"]?.GetValue<string>() is string yorum && !string.IsNullOrWhiteSpace(yorum))
                yorumlar[id] = yorum.Trim().Length > 4000 ? yorum.Trim()[..4000] : yorum.Trim();
        }

        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        int yazilan = 0;
        foreach (Uyari uyari in bekleyenler)
        {
            // Sadece bu istekte sorulan uyarılara yazılır (model listede olmayan bir id uydurursa yok sayılır).
            if (yorumlar.TryGetValue(uyari.Id, out string? yorum) && repo.Getir(uyari.Id) is Uyari kayitli && kayitli.AIYorumu is null)
            {
                kayitli.AIYorumu = yorum;
                yazilan++;
            }
        }
        isBirimi.Kaydet();
        return yazilan;
    }

    public List<Uyari> Listele(bool okunanlarDahil)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Uyari>()
            .Listele(okunanlarDahil ? null : u => !u.OkunduMu, u => u.Hayvan, u => u.Padok)
            .OrderBy(u => u.OkunduMu).ThenByDescending(u => u.OnemDerecesi).ThenByDescending(u => u.Tarih)
            .ToList();
    }

    public int OkunmamisSayisi()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Uyari>().Say(u => !u.OkunduMu);
    }

    public void OkunduIsaretle(IEnumerable<int> idler)
    {
        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        foreach (int id in idler)
        {
            if (repo.Getir(id) is Uyari uyari)
                uyari.OkunduMu = true;
        }
        isBirimi.Kaydet();
    }

    public void TumunuOkunduIsaretle()
    {
        using var isBirimi = new IsBirimi();
        foreach (Uyari uyari in isBirimi.Repo<Uyari>().Bul(u => !u.OkunduMu))
            uyari.OkunduMu = true;
        isBirimi.Kaydet();
    }

    public void Sil(IEnumerable<int> idler)
    {
        using var isBirimi = new IsBirimi();
        var repo = isBirimi.Repo<Uyari>();
        foreach (int id in idler)
        {
            if (repo.Getir(id) is Uyari uyari)
                repo.Sil(uyari);
        }
        isBirimi.Kaydet();
    }

    /// <summary>
    /// "Aynı konu" anahtarı: hayvana ait uyarıda tür + hayvan (rakamlar değişse de aynı sorun),
    /// gruba ait uyarıda tür + mesaj (mesaj grubu ve son kayıt tarihini içerir).
    /// </summary>
    private static string Konu(Uyari u) =>
        u.HayvanId is int hayvanId ? $"{u.Tur}|H{hayvanId}" : $"{u.Tur}|{u.Mesaj}";

    /// <summary>Birebir aynı uyarı: tür + hayvan + mesaj.</summary>
    private static string Tamami(Uyari u) => $"{u.Tur}|H{u.HayvanId}|{u.Mesaj}";

    /// <summary>Kuralların ihtiyaç duyduğu bütün kayıtlar bir kez okunur.</summary>
    private static UyariVerisi VerileriOku()
    {
        DateTime bugun = DateTime.Today;
        List<AsiKaydi> asilar = new AsiKaydiServisi().Listele(); // Sonraki doz durumu hesaplanmış gelir.

        using var isBirimi = new IsBirimi();
        List<Grup> gruplar = isBirimi.Repo<Grup>().Listele(null, g => g.Rasyon);
        var rasyonSatirlari = isBirimi.Repo<RasyonDetay>().Listele().ToLookup(d => d.RasyonId);
        foreach (Grup grup in gruplar.Where(g => g.Rasyon is not null))
            grup.Rasyon!.Detaylar = rasyonSatirlari[grup.Rasyon.Id].ToList();

        return new UyariVerisi
        {
            Bugun = bugun,
            Hayvanlar = isBirimi.Repo<Hayvan>().Listele(h => h.Durum == HayvanDurumu.Aktif, h => h.HayvanTuru, h => h.Grup),
            Tartimlar = isBirimi.Repo<Tartim>().Listele().ToLookup(t => t.HayvanId),
            SutKayitlari = isBirimi.Repo<SutKaydi>().Listele().ToLookup(s => s.HayvanId),
            Asilar = asilar,
            Gruplar = gruplar,
            Yemlemeler = isBirimi.Repo<YemlemeKaydi>().Listele(y => y.Tarih >= bugun.AddDays(-30)).ToLookup(y => y.GrupId)
        };
    }
}
