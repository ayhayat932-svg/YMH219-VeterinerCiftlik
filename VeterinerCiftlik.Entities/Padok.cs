namespace VeterinerCiftlik.Entities;

/// <summary>
/// Hayvanların barındığı bölme.
/// 2. aşamada kamera modülü padok bazında çalışacak ve uyarılar padoğa bağlanacak.
/// </summary>
public class Padok : BaseEntity
{
    private string _ad = string.Empty;
    private int _kapasite;

    public string Ad
    {
        get => _ad;
        set => _ad = ZorunluMetin(value, "Padok adı", 50);
    }

    /// <summary>Padokta barınabilecek en fazla hayvan sayısı.</summary>
    public int Kapasite
    {
        get => _kapasite;
        set => _kapasite = (int)PozitifSayi(value, "Kapasite");
    }

    public ICollection<Grup> Gruplar { get; set; } = new List<Grup>();
    public ICollection<Uyari> Uyarilar { get; set; } = new List<Uyari>();

    public override string ToString() => Ad;
}
