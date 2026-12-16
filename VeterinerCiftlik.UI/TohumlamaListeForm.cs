using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tohumlamalar: sadece Büyükbaş; küpe no seçilince altta o ineğin tohumlamaları listelenir
/// (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Gebe olanlarda beklenen doğum tarihi görünür.
/// </summary>
public class TohumlamaListeForm : HayvanSecimliListeFormTemel
{
    private readonly TohumlamaServisi _servis = new();

    public TohumlamaListeForm() : base(TohumlamaServisi.TohumlananKategoriler, sadeceDisiler: true)
    {
        Text = "Tohumlamalar";
        TarihSutunuEkle("Tarih", "Tohumlama Tarihi");
        EnumSutunuEkle<TohumlamaYontemi>("Yontem", "Yöntem");
        SutunEkle("BogaSperma", "Boğa / Sperma");
        SutunEkle("Tohumlayan", "Tohumlayan");

        // Kontrol yapılmadıysa boş hücre yerine "Yapılmadı" yazsın.
        var kontrolEditor = new RepositoryItemDateEdit { NullText = "Yapılmadı" };
        kontrolEditor.DisplayFormat.FormatType = FormatType.DateTime;
        kontrolEditor.DisplayFormat.FormatString = "dd.MM.yyyy";
        Grid.GridControl.RepositoryItems.Add(kontrolEditor);
        SutunEkle("GebelikKontrolTarihi", "Gebelik Kontrolü").ColumnEdit = kontrolEditor;

        SutunEkle("Durum", "Gebelik Durumu");
        TarihSutunuEkle("BeklenenDogum", "Beklenen Doğum");
        Grid.RowCellStyle += Grid_RowCellStyle;
    }

    protected override string KayitlarAdi => "Tohumlamaları";

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new TohumlamaDuzenleForm(kayitId, hayvanId);

    /// <summary>Sağlık verisi: çiftçi görüntüler, değişiklik veteriner şifresiyle.</summary>
    protected override bool VeterinerKilitli => true;

    protected override void KaydiSil(int id) => _servis.Sil(id);

    /// <summary>Gebe olanlar yeşil ve kalın (temanın "başarılı" rengi).</summary>
    private void Grid_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName == "Durum" && Grid.GetRow(e.RowHandle) is Tohumlama { GebelikSonucu: GebelikSonucu.Gebe })
        {
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }
}
