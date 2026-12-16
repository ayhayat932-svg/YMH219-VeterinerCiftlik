using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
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
        TarihSutunuEkle("SonrakiAsiTarihi", "Sonraki Doz Tarihi");
        SutunEkle("SonrakiDozDurumu", "Sonraki Doz");
        Grid.RowCellStyle += Grid_RowCellStyle;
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

    protected override void KaydiSil(int id) => _servis.Sil(id);

    /// <summary>Geciken doz kırmızı, yaklaşan doz turuncu (renkler temanın kritik / uyarı renkleri).</summary>
    private void Grid_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != "SonrakiDozDurumu" || Grid.GetRow(e.RowHandle) is not AsiKaydi { KalanGun: int kalan })
            return;

        if (kalan < 0)
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        else if (kalan <= AsiKaydiServisi.YaklasmaGunu)
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
        else
            return;

        e.Appearance.FontStyleDelta = FontStyle.Bold;
    }
}
