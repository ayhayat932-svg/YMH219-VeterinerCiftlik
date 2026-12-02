using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Hayvanlarla ilgili tüm işlemler ve iş kuralları.
/// Entity'ler tek alanı denetler ("kilo sıfırdan büyük olmalı"),
/// servis ise alanlar ve kayıtlar arası kuralları ("anne aynı türden dişi olmalı").
/// </summary>
public class HayvanServisi
{
    // ---- Listeleme ----

    public List<Hayvan> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Hayvan>()
            .Listele(null, h => h.HayvanTuru, h => h.Grup, h => h.Anne)
            .OrderBy(h => h.KupeNo)
            .ToList();
    }

    public Hayvan Getir(int id)
    {
        using var isBirimi = new IsBirimi();
        return KayitliHayvan(isBirimi, id);
    }

    public List<HayvanTuru> TurleriListele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<HayvanTuru>().Listele().OrderBy(t => t.Ad).ToList();
    }

    /// <summary>Seçilen türe ait gruplar (sığır, koyun grubuna konulamaz).</summary>
    public List<Grup> GruplariListele(int hayvanTuruId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Grup>().Listele(g => g.HayvanTuruId == hayvanTuruId).OrderBy(g => g.Ad).ToList();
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

    // ---- Ekle / Güncelle / Sil ----

    public void Ekle(Hayvan hayvan)
    {
        using var isBirimi = new IsBirimi();
        KurallariDenetle(isBirimi, hayvan);

        if (hayvan.GrupId is int grupId)
            hayvan.GrupGecmisleri.Add(new GrupGecmisi { GrupId = grupId, GirisTarihi = hayvan.GirisTarihi });

        isBirimi.Repo<Hayvan>().Ekle(hayvan);
        Kaydet(isBirimi, hayvan);
    }

    public void Guncelle(Hayvan yeni)
    {
        using var isBirimi = new IsBirimi();
        Hayvan kayitli = KayitliHayvan(isBirimi, yeni.Id);
        KurallariDenetle(isBirimi, yeni);

        if (kayitli.GrupId != yeni.GrupId)
            GrupDegisikliginiIsle(isBirimi, kayitli.Id, yeni.GrupId);

        kayitli.KupeNo = yeni.KupeNo;
        kayitli.HayvanTuruId = yeni.HayvanTuruId;
        kayitli.Irk = yeni.Irk;
        kayitli.Cinsiyet = yeni.Cinsiyet;
        kayitli.DogumTarihi = yeni.DogumTarihi;
        kayitli.GirisTarihi = yeni.GirisTarihi;
        kayitli.GirisKilosu = yeni.GirisKilosu;
        kayitli.Durum = yeni.Durum;
        kayitli.GrupId = yeni.GrupId;
        kayitli.AnneId = yeni.AnneId;

        Kaydet(isBirimi, yeni);
    }

    /// <summary>
    /// Sadece yanlış girilmiş kayıtlar içindir. Tartım, süt, sağlık gibi kaydı ya da yavrusu olan
    /// hayvanı veritabanı (Restrict) sildirmez; satılan/ölen hayvanın durumu değiştirilmelidir.
    /// </summary>
    public void Sil(int id)
    {
        using var isBirimi = new IsBirimi();
        Hayvan hayvan = KayitliHayvan(isBirimi, id);

        // Grup geçmişini sistem kendisi oluşturduğu için hayvanla birlikte silinir.
        var gecmisRepo = isBirimi.Repo<GrupGecmisi>();
        foreach (GrupGecmisi gecmis in gecmisRepo.Bul(g => g.HayvanId == id))
            gecmisRepo.Sil(gecmis);

        isBirimi.Repo<Hayvan>().Sil(hayvan);

        try
        {
            isBirimi.Kaydet();
        }
        catch (VeritabaniException ex) when (ex.Tur == VeritabaniHataTuru.IliskiIhlali)
        {
            throw new IsKuraliException(
                $"{hayvan.KupeNo} silinemez: bu hayvana bağlı kayıtlar (tartım, süt, sağlık, aşı, yavru...) var.\n" +
                "Hayvan satıldıysa ya da öldüyse silmek yerine durumunu değiştirin.", ex);
        }
    }

    // ---- İş kuralları ----

    private static void KurallariDenetle(IIsBirimi isBirimi, Hayvan hayvan)
    {
        var hayvanlar = isBirimi.Repo<Hayvan>();

        // Sorgularda kullanılacak değerler (EF Core bunları SQL parametresine çevirir).
        int id = hayvan.Id;
        string kupeNo = hayvan.KupeNo;

        if (string.IsNullOrEmpty(kupeNo))
            throw new IsKuraliException("Küpe numarası boş bırakılamaz.");

        if (hayvanlar.VarMi(h => h.KupeNo == kupeNo && h.Id != id))
            throw new IsKuraliException(AyniKupeMesaji(kupeNo));

        if (isBirimi.Repo<HayvanTuru>().Getir(hayvan.HayvanTuruId) is null)
            throw new IsKuraliException("Hayvan türü seçilmelidir.");

        if (hayvan.DogumTarihi > hayvan.GirisTarihi)
            throw new IsKuraliException("Doğum tarihi, çiftliğe giriş tarihinden sonra olamaz.");

        // Satılan/ölen hayvan grupta kalırsa hayvan başı yem hesabı yanlış çıkar.
        if (hayvan.Durum != HayvanDurumu.Aktif)
            hayvan.GrupId = null;

        GrubuDenetle(isBirimi, hayvan);
        AnneyiDenetle(hayvanlar, hayvan);

        // Yavrusu olan bir hayvan sonradan erkek ya da başka tür yapılamaz.
        int turId = hayvan.HayvanTuruId;
        bool erkek = hayvan.Cinsiyet == Cinsiyet.Erkek;
        if (id != 0 && hayvanlar.VarMi(y => y.AnneId == id && (erkek || y.HayvanTuruId != turId)))
            throw new IsKuraliException("Bu hayvanın kayıtlı yavrusu var; cinsiyeti erkek yapılamaz ve türü değiştirilemez.");
    }

    private static void GrubuDenetle(IIsBirimi isBirimi, Hayvan hayvan)
    {
        if (hayvan.GrupId is not int grupId)
            return;

        Grup grup = isBirimi.Repo<Grup>().Getir(grupId)
            ?? throw new IsKuraliException("Seçilen grup bulunamadı, silinmiş olabilir.");

        if (grup.HayvanTuruId != hayvan.HayvanTuruId)
            throw new IsKuraliException($"\"{grup.Ad}\" grubu farklı bir hayvan türüne ait.");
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

    /// <summary>Eski grubun geçmiş kaydını kapatır, yeni grup için kayıt açar.</summary>
    private static void GrupDegisikliginiIsle(IIsBirimi isBirimi, int hayvanId, int? yeniGrupId)
    {
        var gecmisRepo = isBirimi.Repo<GrupGecmisi>();

        foreach (GrupGecmisi acik in gecmisRepo.Bul(g => g.HayvanId == hayvanId && g.CikisTarihi == null))
            acik.CikisTarihi = DateTime.Today;

        if (yeniGrupId is int grupId)
            gecmisRepo.Ekle(new GrupGecmisi { HayvanId = hayvanId, GrupId = grupId, GirisTarihi = DateTime.Today });
    }

    // ---- Yardımcılar ----

    private static Hayvan KayitliHayvan(IIsBirimi isBirimi, int id) =>
        isBirimi.Repo<Hayvan>().Getir(id)
        ?? throw new IsKuraliException("Hayvan kaydı bulunamadı, silinmiş olabilir. Listeyi yenileyin.");

    private static void Kaydet(IIsBirimi isBirimi, Hayvan hayvan)
    {
        try
        {
            isBirimi.Kaydet();
        }
        catch (VeritabaniException ex) when (ex.Tur == VeritabaniHataTuru.BenzersizlikIhlali)
        {
            // Denetim ile kayıt arasında başka biri aynı küpeyi girdiyse son sözü veritabanı söyler.
            throw new IsKuraliException(AyniKupeMesaji(hayvan.KupeNo), ex);
        }
    }

    private static string AyniKupeMesaji(string kupeNo) => $"{kupeNo} küpe numarası başka bir hayvanda kayıtlı.";
}
