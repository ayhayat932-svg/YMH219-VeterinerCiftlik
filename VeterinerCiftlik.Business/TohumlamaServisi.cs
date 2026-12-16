using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Tohumlama kayıtları ve kuralları: sadece büyükbaş dişiler, kontrol tarihi ile sonucu birlikte girilir,
/// gebe bir hayvana beklenen doğumdan önce yeni tohumlama girilmez.
/// </summary>
public class TohumlamaServisi : BaseServis<Tohumlama>
{
    /// <summary>Tohumlama girilebilen tek kategori.</summary>
    public static readonly HayvanKategorisi[] TohumlananKategoriler = [HayvanKategorisi.Buyukbas];

    public override List<Tohumlama> Listele()
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Tohumlama>().Listele(null, t => t.Hayvan)
            .OrderByDescending(t => t.Tarih).ThenBy(t => t.Hayvan.KupeNo)
            .ToList();
    }

    /// <summary>Bir ineğin tohumlamaları (en yenisi üstte); tohumlama ekranında küpe no seçilince.</summary>
    public List<Tohumlama> HayvanaGoreListele(int hayvanId)
    {
        using var isBirimi = new IsBirimi();
        return isBirimi.Repo<Tohumlama>().Listele(t => t.HayvanId == hayvanId, t => t.Hayvan)
            .OrderByDescending(t => t.Tarih)
            .ToList();
    }

    /// <summary>Sağlık verisi: sadece veteriner hekim değiştirebilir, çiftçi görüntüler.</summary>
    private protected override bool VeterinerYetkisiGerekir => true;

    private protected override string SilinememeNedeni => "kayıt başka kayıtlarla ilişkili.";

    private protected override string AyniKayitMesaji(Tohumlama kayit) => "Bu hayvanın o güne ait tohumlaması zaten var.";

    private protected override void KurallariDenetle(IIsBirimi isBirimi, Tohumlama yeni, Tohumlama? eski)
    {
        Hayvan hayvan = HayvanKaydiKurallari.Denetle(isBirimi, yeni.HayvanId, yeni.Tarih, eski?.HayvanId);

        if (isBirimi.Repo<HayvanTuru>().Getir(hayvan.HayvanTuruId)?.Kategori is HayvanKategorisi kategori
            && !TohumlananKategoriler.Contains(kategori))
            throw new IsKuraliException(
                $"{hayvan.KupeNo} {kategori.GorunenAd().ToLower()} kategorisinde; tohumlama sadece büyükbaş hayvanlara girilir.");
        if (hayvan.Cinsiyet != Cinsiyet.Disi)
            throw new IsKuraliException($"{hayvan.KupeNo} dişi değil; tohumlama sadece dişi hayvanlara girilir.");

        if (!Enum.IsDefined(yeni.Yontem))
            throw new IsKuraliException("Tohumlama yöntemi seçilmelidir.");
        if (yeni.GebelikSonucu is GebelikSonucu sonuc && !Enum.IsDefined(sonuc))
            throw new IsKuraliException("Gebelik sonucu geçersiz.");

        // Kontrol tarihi ile sonuç birlikte anlamlı: biri varsa diğeri de olmalı.
        if (yeni.GebelikKontrolTarihi is not null && yeni.GebelikSonucu is null)
            throw new IsKuraliException("Gebelik kontrol tarihi girildiyse sonucu da seçilmelidir.");
        if (yeni.GebelikSonucu is not null && yeni.GebelikKontrolTarihi is null)
            throw new IsKuraliException("Gebelik sonucu için kontrol tarihi de girilmelidir.");
        if (yeni.GebelikKontrolTarihi < yeni.Tarih)
            throw new IsKuraliException("Gebelik kontrolü, tohumlama tarihinden önce olamaz.");

        int id = yeni.Id, hayvanId = yeni.HayvanId;
        DateTime gun = yeni.Tarih;
        if (isBirimi.Repo<Tohumlama>().VarMi(t => t.HayvanId == hayvanId && t.Tarih == gun && t.Id != id))
            throw new IsKuraliException(AyniKayitMesaji(yeni));

        // Gebe bir inek, beklenen doğuma kadar yeniden tohumlanmaz (iki yönde de denetlenir).
        List<Tohumlama> digerleri = isBirimi.Repo<Tohumlama>().Bul(t => t.HayvanId == hayvanId && t.Id != id);
        foreach (Tohumlama diger in digerleri)
        {
            if (GebelikteMi(diger, yeni.Tarih))
                throw new IsKuraliException(
                    $"{hayvan.KupeNo}, {diger.Tarih:dd.MM.yyyy} tohumlamasından gebe (beklenen doğum {diger.BeklenenDogum:dd.MM.yyyy}); " +
                    "bu tarihte yeni tohumlama girilemez.");
            if (GebelikteMi(yeni, diger.Tarih))
                throw new IsKuraliException(
                    $"Bu tohumlama gebe olarak işaretlenirse {diger.Tarih:dd.MM.yyyy} tarihli tohumlama gebelik süresine düşer; önce onu düzeltin.");
        }
    }

    /// <summary>Gebe sonuçlu tohumlamadan sonraki gün, beklenen doğumdan önce mi?</summary>
    private static bool GebelikteMi(Tohumlama gebe, DateTime gun) =>
        gebe.GebelikSonucu == GebelikSonucu.Gebe && gun > gebe.Tarih && gun < gebe.BeklenenDogum;

    private protected override void Aktar(Tohumlama yeni, Tohumlama kayitli)
    {
        kayitli.HayvanId = yeni.HayvanId;
        kayitli.Tarih = yeni.Tarih;
        kayitli.Yontem = yeni.Yontem;
        kayitli.BogaSperma = yeni.BogaSperma;
        kayitli.Tohumlayan = yeni.Tohumlayan;
        kayitli.GebelikKontrolTarihi = yeni.GebelikKontrolTarihi;
        kayitli.GebelikSonucu = yeni.GebelikSonucu;
    }
}
