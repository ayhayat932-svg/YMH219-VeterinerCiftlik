using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Tüm kayıt servislerinin ortak atası. Ekle / Güncelle / Sil adımlarının SIRASI burada bir kez yazılır,
/// tabloya özel kısımları alt sınıflar doldurur (Template Method deseni).
/// abstract metot: alt sınıf yazmak zorunda. virtual metot: isterse değiştirir.
/// </summary>
public abstract class BaseServis<T> where T : BaseEntity
{
    public abstract List<T> Listele();

    public T Getir(int id)
    {
        using var isBirimi = new IsBirimi();
        return KayitliOlan(isBirimi, id);
    }

    /// <summary>Id 0 ise yeni kayıttır, değilse var olan kayıt güncellenir.</summary>
    public void Kaydet(T kayit)
    {
        if (kayit.Id == 0)
            Ekle(kayit);
        else
            Guncelle(kayit);
    }

    public void Ekle(T kayit)
    {
        YetkiyiDenetle();
        using var isBirimi = new IsBirimi();
        KurallariDenetle(isBirimi, kayit, null);
        EklemedenOnce(isBirimi, kayit);
        isBirimi.Repo<T>().Ekle(kayit);
        VeritabaninaYaz(isBirimi, kayit);
    }

    public void Guncelle(T yeni)
    {
        YetkiyiDenetle();
        using var isBirimi = new IsBirimi();
        T kayitli = KayitliOlan(isBirimi, yeni.Id);
        KurallariDenetle(isBirimi, yeni, kayitli);
        GuncellemedenOnce(isBirimi, yeni, kayitli);
        Aktar(yeni, kayitli);
        VeritabaninaYaz(isBirimi, yeni);
    }

    public void Sil(int id)
    {
        YetkiyiDenetle();
        using var isBirimi = new IsBirimi();
        T kayit = KayitliOlan(isBirimi, id);
        SilmedenOnce(isBirimi, kayit);
        isBirimi.Repo<T>().Sil(kayit);

        try
        {
            isBirimi.Kaydet();
        }
        catch (VeritabaniException ex) when (ex.Tur == VeritabaniHataTuru.IliskiIhlali)
        {
            throw new IsKuraliException($"{kayit} silinemez: {SilinememeNedeni}", ex);
        }
    }

    /// <summary>
    /// true ise kayıt ekleme / güncelleme / silme sadece veteriner girişiyle yapılabilir (sağlık verileri).
    /// Kilit sadece ekranda değil burada da denetlenir; başka bir ekrandan çağrılsa da atlanamaz.
    /// </summary>
    private protected virtual bool VeterinerYetkisiGerekir => false;

    private void YetkiyiDenetle()
    {
        if (VeterinerYetkisiGerekir)
            VeterinerYetkisi.Gerektir();
    }

    // ---- Alt sınıfların doldurduğu kısımlar ----
    // private protected: sadece Business katmanındaki alt sınıflar görür, UI göremez.

    /// <summary>Kural ihlalinde IsKuraliException fırlatır. "eski", yeni kayıt eklenirken null'dır.</summary>
    private protected abstract void KurallariDenetle(IIsBirimi isBirimi, T yeni, T? eski);

    /// <summary>Ekrandan gelen değerleri veritabanındaki kayda aktarır.</summary>
    private protected abstract void Aktar(T yeni, T kayitli);

    /// <summary>Bağlı kayıtlar nedeniyle silinemediğinde kullanıcıya gösterilecek açıklama.</summary>
    private protected abstract string SilinememeNedeni { get; }

    /// <summary>Benzersiz olması gereken değer başka kayıtta varsa gösterilecek mesaj.</summary>
    private protected virtual string AyniKayitMesaji(T kayit) => $"\"{kayit}\" adında başka bir kayıt var.";

    private protected virtual void EklemedenOnce(IIsBirimi isBirimi, T kayit) { }

    private protected virtual void GuncellemedenOnce(IIsBirimi isBirimi, T yeni, T kayitli) { }

    private protected virtual void SilmedenOnce(IIsBirimi isBirimi, T kayit) { }

    // ---- Ortak yardımcılar ----

    private static T KayitliOlan(IIsBirimi isBirimi, int id) =>
        isBirimi.Repo<T>().Getir(id)
        ?? throw new IsKuraliException("Kayıt bulunamadı, silinmiş olabilir. Listeyi yenileyin.");

    private void VeritabaninaYaz(IIsBirimi isBirimi, T kayit)
    {
        try
        {
            isBirimi.Kaydet();
        }
        catch (VeritabaniException ex) when (ex.Tur == VeritabaniHataTuru.BenzersizlikIhlali)
        {
            // Denetim ile kayıt arasında başka biri aynı değeri girdiyse son sözü veritabanı söyler.
            throw new IsKuraliException(AyniKayitMesaji(kayit), ex);
        }
    }
}
