using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Hayvanlarla ilgili tüm işlemler ve iş kuralları.
/// Entity'ler tek alanı denetler ("kilo sıfırdan büyük olmalı"),
/// servis ise alanlar ve kayıtlar arası kuralları ("anne aynı türden dişi olmalı").
/// </summary>
public class HayvanServisi : BaseServis<Hayvan>
{
    // ---- Listeleme ----

    public override List<Hayvan> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Hayvan>()
            .Listele(null, h => h.HayvanTuru, h => h.Grup, h => h.Anne)
            .OrderBy(h => h.KupeNo)
            .ToList();
    }

    /// <summary>Bir kategorideki hayvanlar (hayvan ekranındaki kategori filtresi).</summary>
    public List<Hayvan> KategoriyeGoreListele(HayvanKategorisi kategori)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Hayvan>()
            .Listele(h => h.HayvanTuru.Kategori == kategori, h => h.HayvanTuru, h => h.Grup, h => h.Anne)
            .OrderBy(h => h.KupeNo)
            .ToList();
    }

    /// <summary>Anne olarak seçilebilecek hayvanlar: aynı türden, dişi ve hayvanın kendisi olmayan.</summary>
    public List<Hayvan> AnneAdaylariniListele(int hayvanTuruId, int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Hayvan>()
            .Listele(h => h.HayvanTuruId == hayvanTuruId && h.Cinsiyet == Cinsiyet.Disi && h.Id != hayvanId)
            .OrderBy(h => h.KupeNo)
            .ToList();
    }

    // ---- Ekle / Güncelle / Sil adımlarının hayvana özel kısımları ----

    private protected override string AyniKayitMesaji(Hayvan hayvan) =>
        $"{hayvan.KupeNo} başka bir hayvan kaydında kullanılıyor (küpe no, at adı ve sürü adı benzersiz olmalı).";

    // Silme sadece yanlış girilmiş kayıtlar içindir; bağlı kaydı olan hayvanı veritabanı (Restrict) sildirmez.
    private protected override string SilinememeNedeni =>
        "bu hayvana bağlı kayıtlar (tartım, süt, sağlık, aşı, yavru...) var.\n" +
        "Hayvan satıldıysa ya da öldüyse silmek yerine durumunu değiştirin.";

    private protected override void EklemedenOnce(IIsBirimi isBirimi, Hayvan hayvan)
    {
        if (hayvan.GrupId is int grupId)
            hayvan.GrupGecmisleri.Add(new GrupGecmisi { GrupId = grupId, GirisTarihi = hayvan.GirisTarihi });
    }

    /// <summary>Grup değiştiyse eski grubun geçmiş kaydını kapatır, yeni grup için kayıt açar.</summary>
    private protected override void GuncellemedenOnce(IIsBirimi isBirimi, Hayvan yeni, Hayvan kayitli)
    {
        if (yeni.GrupId == kayitli.GrupId)
            return;

        int id = kayitli.Id;
        var gecmisRepo = isBirimi.Repo<GrupGecmisi>();

        foreach (GrupGecmisi acik in gecmisRepo.Bul(g => g.HayvanId == id && g.CikisTarihi == null))
            acik.CikisTarihi = DateTime.Today;

        if (yeni.GrupId is int grupId)
            gecmisRepo.Ekle(new GrupGecmisi { HayvanId = id, GrupId = grupId, GirisTarihi = DateTime.Today });
    }

    /// <summary>Grup geçmişini sistem kendisi oluşturduğu için hayvanla birlikte silinir.</summary>
    private protected override void SilmedenOnce(IIsBirimi isBirimi, Hayvan hayvan)
    {
        int id = hayvan.Id;
        var gecmisRepo = isBirimi.Repo<GrupGecmisi>();
        foreach (GrupGecmisi gecmis in gecmisRepo.Bul(g => g.HayvanId == id))
            gecmisRepo.Sil(gecmis);
    }

    private protected override void Aktar(Hayvan yeni, Hayvan kayitli)
    {
        kayitli.KupeNo = yeni.KupeNo;
        kayitli.Adet = yeni.Adet;
        kayitli.HayvanTuruId = yeni.HayvanTuruId;
        kayitli.Irk = yeni.Irk;
        kayitli.Cinsiyet = yeni.Cinsiyet;
        kayitli.DogumTarihi = yeni.DogumTarihi;
        kayitli.GirisTarihi = yeni.GirisTarihi;
        kayitli.GirisKilosu = yeni.GirisKilosu;
        kayitli.Durum = yeni.Durum;
        kayitli.GrupId = yeni.GrupId;
        kayitli.AnneId = yeni.AnneId;
    }

    // ---- İş kuralları ----

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Hayvan hayvan, Hayvan? eski)
    {
        var hayvanlar = isBirimi.Repo<Hayvan>();

        HayvanTuru tur = isBirimi.Repo<HayvanTuru>().Getir(hayvan.HayvanTuruId)
            ?? throw new IsKuraliException("Hayvan türü seçilmelidir.");
        HayvanKategorisi kategori = tur.Kategori;

        // Küpe numaraları büyük harfle saklanır; at adı ve sürü adı yazıldığı gibi kalır.
        if (kategori.KupeliMi())
            hayvan.KupeNo = hayvan.KupeNo.ToUpperInvariant();

        // Sorgularda kullanılacak değerler (EF Core bunları SQL parametresine çevirir).
        int id = hayvan.Id;
        string kupeNo = hayvan.KupeNo;

        if (string.IsNullOrEmpty(kupeNo))
            throw new IsKuraliException($"{kategori.KimlikEtiketi()} boş bırakılamaz.");

        if (hayvanlar.VarMi(h => h.KupeNo == kupeNo && h.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(hayvan));

        KategoriKurallariniDenetle(hayvan, tur);

        if (hayvan.DogumTarihi > hayvan.GirisTarihi)
            throw new IsKuraliException("Doğum tarihi, çiftliğe giriş tarihinden sonra olamaz.");

        // Satılan/ölen hayvan grupta kalırsa hayvan başı yem hesabı yanlış çıkar.
        if (hayvan.Durum != HayvanDurumu.Aktif)
            hayvan.GrupId = null;

        GrubuDenetle(isBirimi, hayvan, eski);
        AnneyiDenetle(hayvanlar, hayvan);

        // Yavrusu olan bir hayvan sonradan erkek ya da başka tür yapılamaz.
        int turId = hayvan.HayvanTuruId;
        bool disiDegil = hayvan.Cinsiyet != Cinsiyet.Disi;
        if (id != 0 && hayvanlar.VarMi(y => y.AnneId == id && (disiDegil || y.HayvanTuruId != turId)))
            throw new IsKuraliException("Bu hayvanın kayıtlı yavrusu var; cinsiyeti ve türü değiştirilemez.");
    }

    /// <summary>
    /// Kanatlılar sürü olarak (adet ile) tutulur; diğer kategorilerde her kayıt tek bir hayvandır.
    /// </summary>
    private static void KategoriKurallariniDenetle(Hayvan hayvan, HayvanTuru tur)
    {
        if (tur.Kategori.SuruOlarakTutulurMu())
        {
            if (hayvan.AnneId is not null)
                throw new IsKuraliException("Kanatlı sürü kaydında anne seçilemez.");
            return;
        }

        if (hayvan.Adet != 1)
            throw new IsKuraliException(
                $"{tur.Ad} ({tur.Kategori.GorunenAd()}) hayvanları tek tek kaydedilir, adet 1 olmalıdır. " +
                "Adetli sürü kaydı sadece kanatlılar içindir.");

        if (hayvan.Cinsiyet == Cinsiyet.Karisik)
            throw new IsKuraliException("\"Karışık\" cinsiyet sadece kanatlı sürüler içindir.");
    }

    private static void GrubuDenetle(IIsBirimi isBirimi, Hayvan hayvan, Hayvan? eski)
    {
        if (hayvan.GrupId is not int grupId)
            return;

        Grup grup = isBirimi.Repo<Grup>().Getir(grupId)
            ?? throw new IsKuraliException("Seçilen grup bulunamadı, silinmiş olabilir.");

        if (grup.HayvanTuruId != hayvan.HayvanTuruId)
            throw new IsKuraliException($"\"{grup.Ad}\" grubu farklı bir hayvan türüne ait.");

        // Hayvan (ya da sürü) bu gruba yeni giriyorsa ya da sürünün adedi arttıysa padokta yer olmalı.
        // Padoktaki hayvan sayısı = kayıtların adetleri toplamı.
        if ((grupId != eski?.GrupId || hayvan.Adet > eski.Adet) && grup.PadokId is int padokId)
        {
            int id = hayvan.Id;
            int digerleri = isBirimi.Repo<Hayvan>().Bul(h => h.Grup!.PadokId == padokId && h.Id != id).Sum(h => h.Adet);
            PadokServisi.KapasiteyiDenetle(isBirimi.Repo<Padok>().Getir(padokId)!, digerleri + hayvan.Adet);
        }
    }

    private static void AnneyiDenetle(IRepository<Hayvan> hayvanlar, Hayvan hayvan)
    {
        if (hayvan.AnneId is not int anneId)
            return;

        Hayvan anne = hayvanlar.Getir(anneId)
            ?? throw new IsKuraliException("Seçilen anne bulunamadı, silinmiş olabilir.");

        if (anne.Cinsiyet != Cinsiyet.Disi || anne.HayvanTuruId != hayvan.HayvanTuruId)
            throw new IsKuraliException("Anne, aynı türden dişi bir hayvan olmalıdır.");

        if (anne.DogumTarihi >= hayvan.DogumTarihi)
            throw new IsKuraliException("Anne, yavrusundan daha önce doğmuş olmalıdır.");

        // Soy ağacında yukarı çık: hayvan kendi annesi, anneannesi... olamaz.
        for (Hayvan? ata = anne; ata is not null; ata = ata.AnneId is int ustId ? hayvanlar.Getir(ustId) : null)
        {
            if (ata.Id == hayvan.Id)
                throw new IsKuraliException("Bir hayvan kendi soyundan gelen bir hayvanın yavrusu olamaz.");
        }
    }
}
