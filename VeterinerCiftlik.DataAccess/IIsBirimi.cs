using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// İş birimi (Unit of Work): birden çok tabloda yapılan değişikliği tek seferde kaydeder.
/// Örnek: hayvanın grubu değişince hem Hayvanlar hem GrupGecmisleri güncellenir.
/// Kaydet() ya hepsini yazar ya hiçbirini; yarım kalmış kayıt oluşmaz.
/// </summary>
public interface IIsBirimi : IDisposable
{
    IRepository<T> Repo<T>() where T : BaseEntity;

    /// <exception cref="VeritabaniException">Veritabanı bir kural nedeniyle kaydı reddederse.</exception>
    void Kaydet();
}
