using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Tüm uyarı kurallarının soyut atası.
/// Her kural aynı verilere bakar ama farklı bir durumu arar; UyariServisi kuralları bir listede tutar ve
/// hangi kural olduğunu bilmeden hepsinin Denetle metodunu çağırır (çok biçimlilik).
/// Yeni bir kural eklemek için bu sınıftan türeyip UyariServisi'ndeki listeye eklemek yeterlidir.
/// </summary>
public abstract class UyariKurali
{
    /// <summary>Bu kuralın ürettiği uyarıların türü.</summary>
    public abstract UyariTuru Tur { get; }

    /// <summary>Kuralın ne zaman uyardığı (ekranda ve demoda anlatmak için).</summary>
    public abstract string Aciklama { get; }

    /// <summary>Verilere bakıp bulunan her durum için bir uyarı döndürür.</summary>
    internal abstract IEnumerable<Uyari> Denetle(UyariVerisi veri);

    // ---- Alt sınıfların ortak yardımcıları ----

    protected Uyari HayvanUyarisi(Hayvan hayvan, OnemDerecesi onem, string mesaj) =>
        new() { HayvanId = hayvan.Id, PadokId = hayvan.Grup?.PadokId, Tur = Tur, OnemDerecesi = onem, Mesaj = mesaj };

    protected Uyari GrupUyarisi(Grup grup, OnemDerecesi onem, string mesaj) =>
        new() { PadokId = grup.PadokId, Tur = Tur, OnemDerecesi = onem, Mesaj = mesaj };
}

/// <summary>
/// Kuralların baktığı veriler. Veritabanından bir kez okunur, bütün kurallar aynı veriyi kullanır.
/// Kurallar veritabanına dokunmadığı için hızlıdır ve elle hazırlanmış veriyle test edilebilir.
/// </summary>
internal sealed class UyariVerisi
{
    public required DateTime Bugun { get; init; }

    /// <summary>Aktif hayvanlar (türü ve grubuyla).</summary>
    public required List<Hayvan> Hayvanlar { get; init; }

    public required ILookup<int, Tartim> Tartimlar { get; init; }
    public required ILookup<int, SutKaydi> SutKayitlari { get; init; }

    /// <summary>Aşı kayıtları; sonraki doz durumu (KalanGun) hesaplanmış olarak.</summary>
    public required List<AsiKaydi> Asilar { get; init; }

    /// <summary>Gruplar (rasyonun satırlarıyla).</summary>
    public required List<Grup> Gruplar { get; init; }

    public required ILookup<int, YemlemeKaydi> Yemlemeler { get; init; }
}
