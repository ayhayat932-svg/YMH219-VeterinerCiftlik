using System.Globalization;
using System.Text;
using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Aşı programına göre yaklaşan aşıları takip eder: planlanan tarihe <see cref="KacGunOnce"/> gün (ya da daha az)
/// kalan aşılar için yapay zekaya çiftçiye ve veterinere ayrı birer bildirim yazdırır, kaydeder ve e-postayla gönderir.
/// Uygulama açılışında ve açık kaldığı sürece düzenli aralıklarla çağrılır; aynı aşı iki kez hatırlatılmaz.
/// </summary>
public class AsiHatirlatmaServisi
{
    /// <summary>Planlanan tarihten kaç gün önce hatırlatılır.</summary>
    public const int KacGunOnce = 3;

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly IYapayZekaServisi _yapayZeka;
    private readonly IEpostaGonderici _eposta;

    public AsiHatirlatmaServisi() : this(YapayZekaFabrikasi.Olustur(), EpostaFabrikasi.Olustur()) { }

    /// <summary>Yapay zeka ve e-posta dışarıdan verilebilir (testte sahteleri kullanılır).</summary>
    public AsiHatirlatmaServisi(IYapayZekaServisi yapayZeka, IEpostaGonderici eposta)
    {
        _yapayZeka = yapayZeka;
        _eposta = eposta;
    }

    public bool EpostaAyarli => _eposta.Ayarli;

    /// <summary>Hatırlatmalar (en yenisi üstte), kalemleri ve hayvanlarıyla.</summary>
    public List<AsiHatirlatmasi> Listele()
    {
        using var isBirimi = new IsBirimi();
        List<AsiHatirlatmasi> hatirlatmalar = isBirimi.Repo<AsiHatirlatmasi>().Listele();
        var kalemler = isBirimi.Repo<AsiHatirlatmaKalemi>().Listele(null, k => k.Hayvan).ToLookup(k => k.AsiHatirlatmasiId);
        foreach (AsiHatirlatmasi h in hatirlatmalar)
            h.Kalemler = kalemler[h.Id].ToList();
        return hatirlatmalar.OrderByDescending(h => h.Tarih).ToList();
    }

    public int OkunmamisSayisi()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<AsiHatirlatmasi>().Bul(h => !h.OkunduMu).Count;
    }

    public void OkunduIsaretle(int id)
    {
        using var isBirimi = new IsBirimi();
        if (isBirimi.Repo<AsiHatirlatmasi>().Getir(id) is AsiHatirlatmasi h && !h.OkunduMu)
        {
            h.OkunduMu = true;
            isBirimi.Kaydet();
        }
    }

    /// <summary>
    /// Yaklaşan ve henüz hatırlatılmamış aşılar varsa yeni bir hatırlatma oluşturur ve gönderir; yoksa null döner.
    /// Daha önce e-postası gönderilemeyen (ve tarihi geçmemiş) hatırlatmalar da tekrar denenir.
    /// </summary>
    public async Task<AsiHatirlatmasi?> KontrolEtAsync(CancellationToken iptal = default)
    {
        DateTime bugun = DateTime.Today;
        List<YaklasanAsi> yeniler = HatirlatilmamislariBul(new AsiProgramiServisi().YaklasanAsilar(bugun, KacGunOnce));

        AsiHatirlatmasi? hatirlatma = null;
        if (yeniler.Count > 0)
        {
            hatirlatma = await OlusturAsync(yeniler, bugun, iptal);
            await EpostalariGonderAsync(hatirlatma, yeniler, iptal);
        }

        await BekleyenEpostalariGonderAsync(hatirlatma?.Id, iptal);
        return hatirlatma;
    }

    /// <summary>Aynı hayvan / aşı / planlanan tarih daha önce hatırlatıldıysa listeden çıkarılır.</summary>
    private static List<YaklasanAsi> HatirlatilmamislariBul(List<YaklasanAsi> yaklasanlar)
    {
        if (yaklasanlar.Count == 0)
            return yaklasanlar;

        using var isBirimi = new IsBirimi();
        var oncekiler = isBirimi.Repo<AsiHatirlatmaKalemi>().Listele().ToLookup(k => k.HayvanId);
        return yaklasanlar
            .Where(y => !oncekiler[y.Hayvan.Id].Any(k => k.PlanlananTarih.Date == y.PlanlananTarih.Date
                                                         && AsiProgramiServisi.AyniAsiMi(k.AsiAdi, y.Program.AsiAdi)))
            .ToList();
    }

    /// <summary>Metinleri yapay zekaya yazdırır (olmazsa hazır metin) ve hatırlatmayı kalemleriyle kaydeder.</summary>
    private async Task<AsiHatirlatmasi> OlusturAsync(List<YaklasanAsi> yeniler, DateTime bugun, CancellationToken iptal)
    {
        var hatirlatma = new AsiHatirlatmasi
        {
            Tarih = DateTime.Now,
            CiftciMesaji = HazirCiftciMesaji(yeniler, bugun),
            VeterinerMesaji = HazirVeterinerMesaji(yeniler, bugun)
        };

        if (_yapayZeka.Hazir)
        {
            try
            {
                (string ciftci, string veteriner) = await YapayZekayaYazdirAsync(yeniler, bugun, iptal);
                hatirlatma.CiftciMesaji = ciftci;
                hatirlatma.VeterinerMesaji = veteriner;
                hatirlatma.YapayZekaYazdi = true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Yapay zekaya ulaşılamadı ya da cevabı okunamadı: hazır metin kalır, hatırlatma yine de gider.
            }
        }

        foreach (YaklasanAsi y in yeniler)
            hatirlatma.Kalemler.Add(new AsiHatirlatmaKalemi { HayvanId = y.Hayvan.Id, AsiAdi = y.Program.AsiAdi, PlanlananTarih = y.PlanlananTarih.Date });

        using var isBirimi = new IsBirimi();
        isBirimi.Repo<AsiHatirlatmasi>().Ekle(hatirlatma);
        isBirimi.Kaydet();
        return hatirlatma;
    }

    private async Task<(string Ciftci, string Veteriner)> YapayZekayaYazdirAsync(List<YaklasanAsi> yeniler, DateTime bugun, CancellationToken iptal)
    {
        // Hatırlatılan hayvanların ayrıntılı geçmişi (sağlık, tohumlama, süt...) de bağlama eklenir.
        string baglam = CiftlikBaglami.Olustur(string.Join(" ", yeniler.Select(y => y.Hayvan.KupeNo).Distinct()));
        string istek = $$"""
            Aşı programına göre aşağıdaki aşıların zamanı yaklaşıyor (bugün {{bugun:dd.MM.yyyy}}):
            {{Liste(yeniler, bugun, ayrintili: true)}}

            İki ayrı bildirim yaz:
            1) "ciftci": Çiftçiye. Sade ve kısa; hangi gün hangi hayvanlara hangi aşı yapılacak, öncesinde ne hazırlamalı
               (hayvanları ayırmak, aşıyı temin etmek / soğuk zincir, veterinerle gün ve saati netleştirmek gibi).
            2) "veteriner": Veterinere. Hangi hayvanlar, hangi aşı ve tarih; çiftlik verilerine göre dikkat edilmesi
               gerekenler (yakın zamanda hasta olan, gebe ya da zayıflayan hayvan varsa belirt). Kesin teşhis koyma.
            Her biri en fazla 1200 karakter, düz metin (Markdown kullanma). Tarihleri gün.ay.yıl yaz.

            Cevabı sadece şu biçimde JSON olarak ver, başka hiçbir şey yazma:
            {"ciftci": "...", "veteriner": "..."}
            """;

        string cevap = await _yapayZeka.SorAsync(AsistanServisi.SistemTalimati(baglam), [new KonusmaMesaji(true, istek)], iptal);
        var json = YapayZekaJson.Oku(cevap);
        string? ciftci = json["ciftci"]?.GetValue<string>()?.Trim();
        string? veteriner = json["veteriner"]?.GetValue<string>()?.Trim();
        if (string.IsNullOrWhiteSpace(ciftci) || string.IsNullOrWhiteSpace(veteriner))
            throw new IsKuraliException("Yapay zeka bildirim metinlerini boş döndürdü.");
        return (Kisalt(ciftci), Kisalt(veteriner));
    }

    // ---- E-posta ----

    private async Task EpostalariGonderAsync(AsiHatirlatmasi h, List<YaklasanAsi> kalemler, CancellationToken iptal)
    {
        if (!_eposta.Ayarli)
        {
            DurumuKaydet(h.Id, false, false, "E-posta ayarlı değil (sadece uygulamada gösterildi).");
            return;
        }

        string konu = Konu(kalemler.Select(k => (k.PlanlananTarih, k.Program.AsiAdi)));
        var hatalar = new List<string>();
        bool ciftci = await GonderAsync(_eposta.CiftciAdresi, konu, h.CiftciMesaji, hatalar, iptal);
        bool veteriner = await GonderAsync(_eposta.VeterinerAdresi, konu, h.VeterinerMesaji, hatalar, iptal);
        DurumuKaydet(h.Id, ciftci, veteriner, Durum(ciftci, veteriner, hatalar));
    }

    /// <summary>E-postası gönderilemeyen ve en yakın aşı tarihi geçmemiş hatırlatmaları tekrar dener.</summary>
    private async Task BekleyenEpostalariGonderAsync(int? haric, CancellationToken iptal)
    {
        if (!_eposta.Ayarli)
            return;

        DateTime bugun = DateTime.Today;
        foreach (AsiHatirlatmasi h in Listele().Where(h => h.Id != haric && h.EnYakinTarih >= bugun))
        {
            bool ciftciBekliyor = !h.CiftciyeGonderildi && _eposta.CiftciAdresi is not null;
            bool veterinerBekliyor = !h.VeterinereGonderildi && _eposta.VeterinerAdresi is not null;
            if (!ciftciBekliyor && !veterinerBekliyor)
                continue;

            string konu = Konu(h.Kalemler.Select(k => (k.PlanlananTarih, k.AsiAdi)));
            var hatalar = new List<string>();
            bool ciftci = h.CiftciyeGonderildi || (ciftciBekliyor && await GonderAsync(_eposta.CiftciAdresi, konu, h.CiftciMesaji, hatalar, iptal));
            bool veteriner = h.VeterinereGonderildi || (veterinerBekliyor && await GonderAsync(_eposta.VeterinerAdresi, konu, h.VeterinerMesaji, hatalar, iptal));
            DurumuKaydet(h.Id, ciftci, veteriner, Durum(ciftci, veteriner, hatalar));
        }
    }

    /// <summary>Adres yoksa göndermez (false). Hata olursa mesajı listeye ekler, false döner.</summary>
    private async Task<bool> GonderAsync(string? adres, string konu, string metin, List<string> hatalar, CancellationToken iptal)
    {
        if (adres is null)
            return false;
        try
        {
            await _eposta.GonderAsync(adres, konu, metin, iptal);
            return true;
        }
        catch (IsKuraliException ex)
        {
            hatalar.Add(ex.Message);
            return false;
        }
    }

    private string Durum(bool ciftci, bool veteriner, List<string> hatalar)
    {
        var parcalar = new List<string>();
        if (ciftci) parcalar.Add("çiftçiye gönderildi");
        if (veteriner) parcalar.Add("veterinere gönderildi");
        if (_eposta.CiftciAdresi is null) parcalar.Add("çiftçi adresi yok");
        if (_eposta.VeterinerAdresi is null) parcalar.Add("veteriner adresi yok");
        string durum = string.Join(", ", parcalar);
        if (hatalar.Count > 0)
            durum += (durum.Length > 0 ? ". " : "") + "Gönderilemedi, tekrar denenecek: " + string.Join(" ", hatalar);
        return char.ToUpper(durum[0], Tr) + durum[1..];
    }

    private static void DurumuKaydet(int id, bool ciftci, bool veteriner, string durum)
    {
        using var isBirimi = new IsBirimi();
        if (isBirimi.Repo<AsiHatirlatmasi>().Getir(id) is not AsiHatirlatmasi h)
            return;
        h.CiftciyeGonderildi = ciftci;
        h.VeterinereGonderildi = veteriner;
        h.EpostaDurumu = durum;
        isBirimi.Kaydet();
    }

    private static string Konu(IEnumerable<(DateTime Tarih, string Asi)> kalemler)
    {
        var gruplar = kalemler.Select(k => (Tarih: k.Tarih.Date, k.Asi)).Distinct().OrderBy(k => k.Tarih).ToList();
        string ilk = $"{gruplar[0].Tarih:dd.MM.yyyy} {gruplar[0].Asi}";
        return "Aşı hatırlatması: " + ilk + (gruplar.Count > 1 ? $" ve {gruplar.Count - 1} aşı daha" : "");
    }

    // ---- Hazır metinler (yapay zeka yoksa) ----

    private static string HazirCiftciMesaji(List<YaklasanAsi> y, DateTime bugun) =>
        "Yaklaşan aşılar:\n" + Liste(y, bugun, ayrintili: false) +
        "\nAşı gününden önce hayvanları ayırmayı, aşıyı (soğuk zincirde) temin etmeyi ve veterinerle gün / saati netleştirmeyi unutmayın.";

    private static string HazirVeterinerMesaji(List<YaklasanAsi> y, DateTime bugun) =>
        "Aşı programına göre yaklaşan aşılar:\n" + Liste(y, bugun, ayrintili: true);

    /// <summary>Tarih ve aşıya göre gruplanmış satırlar: "• 19.12.2026 Cuma (3 gün sonra) – Şap: TR-100, TR-102".</summary>
    private static string Liste(List<YaklasanAsi> y, DateTime bugun, bool ayrintili)
    {
        var m = new StringBuilder();
        foreach (var g in y.GroupBy(k => (k.PlanlananTarih.Date, k.Program.AsiAdi)).OrderBy(g => g.Key.Date))
        {
            YaklasanAsi ilk = g.First();
            string ne = ayrintili ? $"{g.Key.AsiAdi} ({ilk.Hayvan.HayvanTuru.Ad}, {ilk.Program.TekrarGun} günde bir)" : g.Key.AsiAdi;
            string hayvanlar = string.Join(", ", g.Select(k => ayrintili
                ? $"{k.Hayvan.KupeNo} ({(k.SonYapilan is DateTime s ? $"son aşı {s:dd.MM.yyyy}" : "ilk aşı")})"
                : k.Hayvan.KupeNo));
            m.AppendLine($"• {g.Key.Date.ToString("dd.MM.yyyy dddd", Tr)} ({Kalan(ilk.KalanGun)}) – {ne}: {hayvanlar}");
        }
        return m.ToString();
    }

    private static string Kalan(int gun) => gun switch
    {
        > 0 => $"{gun} gün sonra",
        0 => "bugün",
        _ => $"{-gun} gün gecikti"
    };

    private static string Kisalt(string s) => s.Length > 4000 ? s[..4000] : s;
}
