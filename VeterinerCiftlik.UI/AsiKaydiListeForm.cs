using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Aşı kayıtları: kategori → küpe no / kümes / ad seçilir, altta o hayvanın aşıları listelenir
/// (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Kanatlıda tek tek aşı değil kümese ilaç verildiği için
/// sütunlar "Verilen İlaç" ve "Veriliş Tarihi" olur.
/// </summary>
public class AsiKaydiListeForm : HayvanSecimliListeFormTemel
{
    private readonly AsiKaydiServisi _servis = new();
    private readonly GridColumn _colTarih, _colAsi;

    public AsiKaydiListeForm() : base(kategoriler: null)
    {
        Text = "Aşı Kayıtları";
        TarihSutunuEkle("Tarih", "Aşı Tarihi");
        _colTarih = Grid.Columns["Tarih"];
        _colAsi = SutunEkle("AsiAdi", "Aşı");
    }

    protected override string KayitlarAdi => "Aşı kayıtlarını";

    protected override void KategoriyeGoreDuzenle(HayvanKategorisi? kategori)
    {
        bool kumes = kategori == HayvanKategorisi.Kanatli;
        _colAsi.Caption = kategori?.AsiEtiketi() ?? "Aşı";
        _colTarih.Caption = kumes ? "Veriliş Tarihi" : "Aşı Tarihi";
    }

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new AsiKaydiDuzenleForm(kayitId, hayvanId);

    /// <summary>Sağlık verisi: çiftçi görüntüler, değişiklik veteriner şifresiyle.</summary>
    protected override bool VeterinerKilitli => true;

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
