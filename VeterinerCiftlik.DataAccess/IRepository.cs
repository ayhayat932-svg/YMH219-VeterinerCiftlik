using System.Linq.Expressions;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// Tüm tablolar için ortak veri erişim sözleşmesi.
/// Generic olduğu için 16 tablo için 16 ayrı sınıf yazmak gerekmez: IRepository&lt;Hayvan&gt;, IRepository&lt;Yem&gt;...
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Ekranda göstermek için salt okunur liste.
    /// "iliskiler" ile bağlı kayıtlar da getirilir, ör. Listele(null, h => h.HayvanTuru).
    /// </summary>
    List<T> Listele(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] iliskiler);

    /// <summary>
    /// Değiştirmek için kayıt getirir. EF Core bu nesneleri izler (change tracking):
    /// property'lerini değiştirip Kaydet() demek güncelleme için yeterlidir, ayrı bir Guncelle metodu gerekmez.
    /// </summary>
    List<T> Bul(Expression<Func<T, bool>> filtre);

    /// <summary>Id ile tek kayıt getirir (izlenir). Kayıt yoksa null döner.</summary>
    T? Getir(int id);

    bool VarMi(Expression<Func<T, bool>> kosul);

    int Say(Expression<Func<T, bool>> kosul);

    void Ekle(T kayit);

    void Sil(T kayit);
}
