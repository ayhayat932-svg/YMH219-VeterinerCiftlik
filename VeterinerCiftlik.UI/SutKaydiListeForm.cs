using DevExpress.Data;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Süt kayıtları: sadece büyükbaş ve küçükbaş seçilebilir; küpe no seçilince altta o hayvanın
/// süt kayıtları listelenir (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Küpe listesinde sadece dişiler var.
/// </summary>
public class SutKaydiListeForm : HayvanSecimliListeFormTemel
{
    private readonly SutKaydiServisi _servis = new();

    public SutKaydiListeForm() : base(SutKaydiServisi.SutVerenKategoriler, sadeceDisiler: true)
    {
        Text = "Süt Kayıtları";
        TarihSutunuEkle("Tarih", "Tarih");
        SutunEkle("Laktasyon.No", "Laktasyon", "{0}. laktasyon");
        SutunEkle("LaktasyonGunu", "Laktasyon Günü", "{0}. gün");
        SutunEkle("GunlukVerimLt", "Günlük Verim", "{0:n2} lt")
            .Summary.Add(SummaryItemType.Sum, "GunlukVerimLt", "Toplam: {0:n2} lt");
        GrafikEkle("Günlük süt verimi", "lt");
    }

    /// <summary>Süt eğrisi: günlük verimin zamanla değişimi (ani düşüşler grafikte hemen görünür).</summary>
    protected override IEnumerable<(DateTime Tarih, double Deger)> GrafikNoktalari(IReadOnlyList<BaseEntity> kayitlar) =>
        kayitlar.OfType<SutKaydi>().Select(s => (s.Tarih, (double)s.GunlukVerimLt));

    protected override string KayitlarAdi => "Süt kayıtlarını";

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new SutKaydiDuzenleForm(kayitId, hayvanId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
