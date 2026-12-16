using System.Linq.Expressions;
using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

public class TartimServisi : BaseServis<Tartim>
{
    /// <summary>
    /// Tartımlar, her biri için önceki tartıma göre günlük canlı ağırlık artışı hesaplanmış olarak gelir.
    /// Hayvanın ilk tartımı, çiftliğe giriş kilosu ve tarihiyle karşılaştırılır.
    /// </summary>
    public override List<Tartim> Listele() => ArtislaListele(null);

    /// <summary>Bir hayvan kategorisindeki tartımlar (tartım ekranındaki kategori filtresi).</summary>
    public List<Tartim> KategoriyeGoreListele(HayvanKategorisi kategori) =>
        ArtislaListele(t => t.Hayvan.HayvanTuru.Kategori == kategori);

    private static List<Tartim> ArtislaListele(Expression<Func<Tartim, bool>>? filtre)
    {
        using var isBirimi = new IsBirimi();
        // Artış hayvanın kendi tartımları arasında hesaplandığı için filtre hayvan bazında olmalı (kategori gibi).
        List<Tartim> tartimlar = isBirimi.Repo<Tartim>().Listele(filtre, t => t.Hayvan);

        foreach (var hayvaninTartimlari in tartimlar.GroupBy(t => t.HayvanId))
        {
            Hayvan hayvan = hayvaninTartimlari.First().Hayvan;
            DateTime oncekiTarih = hayvan.GirisTarihi;
            decimal oncekiKilo = hayvan.GirisKilosu;

            foreach (Tartim tartim in hayvaninTartimlari.OrderBy(t => t.Tarih))
            {
                int gun = (tartim.Tarih.Date - oncekiTarih.Date).Days;
                tartim.OncekiKilo = oncekiKilo;
                tartim.GunlukArtis = gun > 0 ? (tartim.Kilo - oncekiKilo) / gun : null;

                oncekiTarih = tartim.Tarih;
                oncekiKilo = tartim.Kilo;
            }
        }

        return tartimlar.OrderByDescending(t => t.Tarih).ThenBy(t => t.Hayvan.KupeNo).ToList();
    }

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(Tartim tartim) => "Bu hayvanın o güne ait tartımı zaten var.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Tartim yeni, Tartim? eski)
    {
        HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);

        int id = yeni.Id, hayvanId = yeni.HayvanId;
        DateTime gun = yeni.Tarih.Date;
        if (isBirimi.Repo<Tartim>().VarMi(t => t.HayvanId == hayvanId && t.Tarih.Date == gun && t.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));
    }

    private protected override void Aktar(Tartim yeni, Tartim kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.Tarih = yeni.Tarih;
        kayitli.Kilo = yeni.Kilo;
    }
}
