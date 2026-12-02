using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.DataAccess;

/// <summary>
/// Her işlem için kısa ömürlü bir DbContext açar, "using" bloğu bitince kapatır.
/// Böylece ekran saatlerce açık kalsa bile bağlantı ve eski veri bellekte tutulmaz.
/// </summary>
public class IsBirimi : IIsBirimi
{
    private readonly VeterinerCiftlikContext _context = new();

    public IRepository<T> Repo<T>() where T : BaseEntity => new Repository<T>(_context);

    public void Kaydet()
    {
        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql)
        {
            // SQL Server'ın hata numaralarını üst katmanların anlayacağı türe çeviriyoruz.
            var tur = sql.Number switch
            {
                2601 or 2627 => VeritabaniHataTuru.BenzersizlikIhlali,
                547 => VeritabaniHataTuru.IliskiIhlali,
                _ => VeritabaniHataTuru.Diger
            };
            throw new VeritabaniException(tur, sql.Message, ex);
        }
    }

    public void Dispose() => _context.Dispose();
}
