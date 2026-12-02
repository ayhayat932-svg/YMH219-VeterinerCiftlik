using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.DataAccess;

/// <summary>IRepository sözleşmesinin EF Core ile yazılmış hali.</summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly DbSet<T> _tablo;

    public Repository(VeterinerCiftlikContext context)
    {
        _tablo = context.Set<T>();
    }

    public List<T> Listele(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] iliskiler)
    {
        // AsNoTracking: sadece göstereceğimiz kayıtları EF Core'un izlemesine gerek yok, daha hızlıdır.
        IQueryable<T> sorgu = _tablo.AsNoTracking();

        // Include: SQL'deki JOIN. Eklenmezse hayvan.HayvanTuru null gelir.
        foreach (var iliski in iliskiler)
            sorgu = sorgu.Include(iliski);

        if (filtre is not null)
            sorgu = sorgu.Where(filtre);

        return sorgu.ToList(); // SQL bu satırda çalışır.
    }

    public List<T> Bul(Expression<Func<T, bool>> filtre) => _tablo.Where(filtre).ToList();

    public T? Getir(int id) => _tablo.Find(id);

    public bool VarMi(Expression<Func<T, bool>> kosul) => _tablo.Any(kosul);

    public int Say(Expression<Func<T, bool>> kosul) => _tablo.Count(kosul);

    public void Ekle(T kayit) => _tablo.Add(kayit);

    public void Sil(T kayit) => _tablo.Remove(kayit);
}
