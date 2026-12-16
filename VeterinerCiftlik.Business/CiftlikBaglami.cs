using System.Globalization;
using System.Text;
using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Yapay zekaya gönderilecek çiftlik verilerini okunabilir bir metne çevirir.
/// Model veritabanını göremez; ona sadece burada hazırlanan özet gösterilir.
/// Metin uzunluğu sınırlı tutulur (her hayvanın her kaydı değil, özet + soruda geçen hayvanların ayrıntısı).
/// </summary>
public static class CiftlikBaglami
{
    private const int EnFazlaHayvanSatiri = 60;
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    /// <param name="soru">Veterinerin sorusu; içinde geçen küpe numaralarının ayrıntılı geçmişi eklenir.</param>
    public static string Olustur(string? soru = null)
    {
        DateTime bugun = DateTime.Today;
        var m = new StringBuilder();

        using var isBirimi = new IsBirimi();
        List<Hayvan> hayvanlar = isBirimi.Repo<Hayvan>().Listele(null, h => h.HayvanTuru, h => h.Grup);
        List<Hayvan> aktifler = hayvanlar.Where(h => h.Durum == HayvanDurumu.Aktif).ToList();
        List<Grup> gruplar = isBirimi.Repo<Grup>().Listele(null, g => g.Rasyon, g => g.Padok);
        var tartimlar = isBirimi.Repo<Tartim>().Listele().ToLookup(t => t.HayvanId);
        var sutler = isBirimi.Repo<SutKaydi>().Listele(s => s.Tarih >= bugun.AddDays(-14), s => s.Laktasyon).ToLookup(s => s.HayvanId);
        var yemlemeler = isBirimi.Repo<YemlemeKaydi>().Listele(y => y.Tarih >= bugun.AddDays(-14), y => y.Yem).ToLookup(y => y.GrupId);
        List<SaglikKaydi> saglik = isBirimi.Repo<SaglikKaydi>().Listele(s => s.Tarih >= bugun.AddDays(-60), s => s.Hayvan);
        List<Uyari> uyarilar = isBirimi.Repo<Uyari>().Listele(u => !u.OkunduMu, u => u.Hayvan);
        List<AsiKaydi> takipAsilari = new AsiKaydiServisi().TakipGerekenler();

        m.AppendLine($"Bugünün tarihi: {bugun.ToString("dd MMMM yyyy, dddd", Tr)}");
        m.AppendLine();

        // ---- Sürü özeti ----
        m.AppendLine("## Sürü özeti");
        // Sayılar adetlerin toplamıdır: kanatlılar sürü kaydı olarak tutulur (bir kayıt = adedi kadar hayvan).
        m.AppendLine($"Aktif hayvan: {aktifler.Sum(h => h.Adet)} (satılan: {hayvanlar.Where(h => h.Durum == HayvanDurumu.Satildi).Sum(h => h.Adet)}, ölen: {hayvanlar.Where(h => h.Durum == HayvanDurumu.Oldu).Sum(h => h.Adet)})");
        foreach (var tur in aktifler.GroupBy(h => h.HayvanTuruId))
        {
            HayvanTuru t = tur.First().HayvanTuru;
            string ayrinti = t.Kategori.SuruOlarakTutulurMu()
                ? $"{tur.Count()} sürü"
                : $"{tur.Count(h => h.Cinsiyet == Cinsiyet.Disi)} dişi, {tur.Count(h => h.Cinsiyet == Cinsiyet.Erkek)} erkek";
            m.AppendLine($"- {t.Ad} ({Enum(t.Kategori)}): {tur.Sum(h => h.Adet)} ({ayrinti})");
        }
        m.AppendLine();

        // ---- Gruplar ----
        m.AppendLine("## Gruplar (son 14 gün yemleme)");
        foreach (Grup g in gruplar)
        {
            int sayi = aktifler.Where(h => h.GrupId == g.Id).Sum(h => h.Adet);
            var yem = yemlemeler[g.Id].ToList();
            string yemOzeti = yem.Count == 0
                ? "yemleme kaydı yok"
                : $"son yemleme {yem.Max(y => y.Tarih):dd.MM}, 14 günde toplam {yem.Sum(y => y.ToplamKg):n0} kg " +
                  $"({string.Join(", ", yem.GroupBy(y => y.Yem.Ad).Select(x => $"{x.Key} {x.Sum(y => y.ToplamKg):n0} kg"))})";
            m.AppendLine($"- {g.Ad} [{Enum(g.Amac)}, {sayi} hayvan, padok: {g.Padok?.Ad ?? "-"}, rasyon: {g.Rasyon?.Ad ?? "-"}]: {yemOzeti}");
        }
        m.AppendLine();

        // ---- Yem stoku ----
        List<Yem> yemler = isBirimi.Repo<Yem>().Listele();
        if (yemler.Count > 0)
        {
            m.AppendLine("## Yem stoku (son 14 günün ortalama tüketimine göre kaç gün yeteceği)");
            var tuketim = yemlemeler.SelectMany(g => g).GroupBy(y => y.YemId).ToDictionary(g => g.Key, g => g.Sum(y => y.ToplamKg) / 14m);
            foreach (Yem y in yemler.OrderBy(y => y.Ad))
            {
                decimal gunluk = tuketim.GetValueOrDefault(y.Id);
                string yeterlilik = gunluk > 0 ? $", günde ort. {gunluk:n1} kg kullanılıyor, yaklaşık {y.Stok / gunluk:n0} gün yeter" : ", son 14 günde kullanılmadı";
                m.AppendLine($"- {y.Ad} ({Enum(y.Tur)}): stok {y.Stok:n0} kg, {y.BirimFiyat:n2} TL/kg{yeterlilik}");
            }
            m.AppendLine();
        }

        // ---- Besi performansı ----
        List<BesiPerformansSatiri> performans = new BesiPerformansServisi().Hesapla(bugun.AddDays(-60), bugun);
        m.AppendLine("## Besi performansı (son 60 gün, tartımı olan hayvanlar)");
        if (performans.Count == 0)
            m.AppendLine("Hesaplanacak tartım yok.");
        else
        {
            decimal? suruYdo = BesiPerformansServisi.SuruYemDonusumOrani(performans);
            m.AppendLine($"Ortalama günlük artış: {performans.Average(p => p.GunlukArtis):n3} kg/gün; sürü yem dönüşüm oranı: {(suruYdo is decimal y ? y.ToString("n2") : "hesaplanamadı")}");
            foreach (BesiPerformansSatiri p in performans.OrderBy(p => p.GunlukArtis).Take(EnFazlaHayvanSatiri))
                m.AppendLine($"- {p.KupeNo}{(p.Adet > 1 ? $" (sürü, {p.Adet} hayvan, kilolar ortalama)" : "")} ({p.Grup ?? "grupsuz"}): {p.BaslangicKilo:n2} → {p.BitisKilo:n2} kg, {p.Gun} gün, {p.GunlukArtis:n3} kg/gün" +
                             (p.YemDonusumOrani is decimal ydo ? $", YDO {ydo:n2}" : ""));
        }
        m.AppendLine();

        // ---- Hayvan listesi ----
        m.AppendLine("## Aktif hayvanlar (küpe no / at adı / sürü adı; tür; cinsiyet; yaş; grup; son tartım)");
        m.AppendLine("Kanatlılar sürü olarak kayıtlıdır: adet yazılır, kilolar hayvan başı ortalamadır.");
        foreach (Hayvan h in aktifler.OrderBy(h => h.KupeNo).Take(EnFazlaHayvanSatiri))
        {
            Tartim? son = tartimlar[h.Id].MaxBy(t => t.Tarih);
            m.AppendLine($"- {h.KupeNo}{(h.Adet > 1 ? $" (sürü, {h.Adet} adet)" : "")}; {h.HayvanTuru.Ad}{(h.Irk is null ? "" : " " + h.Irk)}; {Enum(h.Cinsiyet)}; " +
                         $"{(h.YasAy is int ay ? ay + " ay" : "yaş bilinmiyor")}; {h.Grup?.Ad ?? "grupsuz"}; " +
                         (son is null ? $"tartım yok (giriş {h.GirisKilosu:n2} kg)" : $"{son.Kilo:n2} kg ({son.Tarih:dd.MM})"));
        }
        if (aktifler.Count > EnFazlaHayvanSatiri)
            m.AppendLine($"(... ve {aktifler.Count - EnFazlaHayvanSatiri} hayvan daha)");
        m.AppendLine();

        // ---- Süt ----
        var sutVerenler = aktifler.Where(h => sutler[h.Id].Any()).ToList();
        if (sutVerenler.Count > 0)
        {
            m.AppendLine("## Süt (son 14 gün, günlük ortalama ve son kayıt)");
            foreach (Hayvan h in sutVerenler.Take(EnFazlaHayvanSatiri))
            {
                var kayitlar = sutler[h.Id].OrderBy(s => s.Tarih).ToList();
                SutKaydi son = kayitlar[^1];
                m.AppendLine($"- {h.KupeNo}: ortalama {kayitlar.Average(s => s.GunlukVerimLt):n1} lt, son {son.GunlukVerimLt:n1} lt ({son.Tarih:dd.MM}; {son.Laktasyon.No}. laktasyonun {son.LaktasyonGunu}. günü)");
            }
            m.AppendLine();
        }

        // ---- Sağlık ----
        m.AppendLine("## Sağlık kayıtları (son 60 gün)");
        if (saglik.Count == 0)
            m.AppendLine("Kayıt yok.");
        foreach (SaglikKaydi s in saglik.OrderByDescending(s => s.Tarih).Take(30))
            m.AppendLine($"- {s.Tarih:dd.MM} {s.Hayvan.KupeNo}: belirti: {s.Belirti}" +
                         (s.Teshis is null ? "" : $"; teşhis: {s.Teshis}") + (s.Tedavi is null ? "" : $"; tedavi: {s.Tedavi}"));
        m.AppendLine();

        // ---- Aşılar ve uyarılar ----
        m.AppendLine("## Geciken / yaklaşan aşılar");
        if (takipAsilari.Count == 0)
            m.AppendLine("Yok.");
        foreach (AsiKaydi a in takipAsilari)
            m.AppendLine($"- {a.Hayvan.KupeNo}: {a.AsiAdi}, sonraki doz {a.SonrakiAsiTarihi:dd.MM.yyyy} ({a.SonrakiDozDurumu})");
        m.AppendLine();

        m.AppendLine("## Okunmamış sistem uyarıları (kurallarla tespit edildi)");
        if (uyarilar.Count == 0)
            m.AppendLine("Yok.");
        foreach (Uyari u in uyarilar.OrderByDescending(u => u.OnemDerecesi).Take(30))
            m.AppendLine($"- [{Enum(u.OnemDerecesi)}] {Enum(u.Tur)}: {u.Mesaj}");

        // ---- Soruda geçen hayvanların ayrıntısı ----
        if (!string.IsNullOrWhiteSpace(soru))
        {
            foreach (Hayvan h in hayvanlar.Where(h => soru.Contains(h.KupeNo, StringComparison.OrdinalIgnoreCase)).Take(5))
                HayvanAyrintisi(m, isBirimi, h, tartimlar[h.Id]);
        }

        return m.ToString();
    }

    private static void HayvanAyrintisi(StringBuilder m, IIsBirimi isBirimi, Hayvan h, IEnumerable<Tartim> tartimlar)
    {
        int id = h.Id;
        m.AppendLine();
        m.AppendLine($"## {h.KupeNo} ayrıntılı geçmiş");
        m.AppendLine($"Tür: {h.HayvanTuru.Ad}, ırk: {h.Irk ?? "-"}, cinsiyet: {Enum(h.Cinsiyet)}, doğum: {h.DogumTarihi:dd.MM.yyyy}, " +
                     $"giriş: {h.GirisTarihi:dd.MM.yyyy} ({h.GirisKilosu:n2} kg), durum: {Enum(h.Durum)}, grup: {h.Grup?.Ad ?? "-"}");
        m.AppendLine("Tartımlar: " + (tartimlar.Any() ? string.Join("; ", tartimlar.OrderBy(t => t.Tarih).Select(t => $"{t.Tarih:dd.MM.yy} {t.Kilo:n2} kg")) : "yok"));

        var saglik = isBirimi.Repo<SaglikKaydi>().Listele(s => s.HayvanId == id).OrderBy(s => s.Tarih).ToList();
        m.AppendLine("Sağlık: " + (saglik.Count == 0 ? "kayıt yok" : string.Join("; ", saglik.Select(s =>
            $"{s.Tarih:dd.MM.yy} {s.Belirti}" + (s.Teshis is null ? "" : $" / teşhis: {s.Teshis}") + (s.Tedavi is null ? "" : $" / tedavi: {s.Tedavi}")))));

        var asilar = isBirimi.Repo<AsiKaydi>().Listele(a => a.HayvanId == id).OrderBy(a => a.Tarih).ToList();
        m.AppendLine("Aşılar: " + (asilar.Count == 0 ? "kayıt yok" : string.Join("; ", asilar.Select(a =>
            $"{a.Tarih:dd.MM.yy} {a.AsiAdi}" + (a.SonrakiAsiTarihi is DateTime s ? $" (sonraki {s:dd.MM.yy})" : "")))));

        var tohumlamalar = isBirimi.Repo<Tohumlama>().Listele(t => t.HayvanId == id).OrderBy(t => t.Tarih).ToList();
        if (tohumlamalar.Count > 0)
            m.AppendLine("Tohumlamalar: " + string.Join("; ", tohumlamalar.Select(t =>
                $"{t.Tarih:dd.MM.yy} {Enum(t.Yontem)} - {t.Durum}" +
                (t.GebelikSonucu == GebelikSonucu.Gebe ? $" (beklenen doğum {t.BeklenenDogum:dd.MM.yy})" : ""))));

        var laktasyonlar = new LaktasyonServisi().HayvanaGoreListele(id);
        if (laktasyonlar.Count > 0)
            m.AppendLine("Laktasyonlar: " + string.Join("; ", laktasyonlar.Select(l =>
                $"{l.No}. laktasyon {l.Baslangic:dd.MM.yy} - " + (l.Bitis is DateTime b ? $"{b:dd.MM.yy}" : "devam ediyor") +
                $" ({l.SagimGunu} gün" + (l.OrtalamaGunlukVerim is decimal o ? $", ort. {o:n1} lt/gün" : "") +
                (l.KuruDonemGun is int k ? $", kuru dönem {k} gün" : "") + ")")));

        var sut = isBirimi.Repo<SutKaydi>().Listele(s => s.HayvanId == id).OrderBy(s => s.Tarih).TakeLast(14).ToList();
        if (sut.Count > 0)
            m.AppendLine("Süt (son 14 kayıt): " + string.Join("; ", sut.Select(s => $"{s.Tarih:dd.MM} {s.GunlukVerimLt:n1} lt")));
    }

    /// <summary>Enum'un ekrandaki Türkçe adını ([Display]) verir.</summary>
    private static string Enum<T>(T deger) where T : struct, System.Enum =>
        VeterinerCiftlik.Entities.Enums.EnumUzantilari.GorunenAd(deger);
}
