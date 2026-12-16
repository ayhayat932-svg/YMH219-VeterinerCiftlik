using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class AsiKaydiListeForm : ListeFormTemel
{
    private readonly AsiKaydiServisi _servis = new();

    public AsiKaydiListeForm()
    {
        Text = "Aşı Kayıtları";
        TarihSutunuEkle("Tarih", "Aşı Tarihi");
        SutunEkle("Hayvan.KupeNo", "Hayvan / Sürü");
        SutunEkle("AsiAdi", "Aşı");
        TarihSutunuEkle("SonrakiAsiTarihi", "Sonraki Doz Tarihi");
        SutunEkle("SonrakiDozDurumu", "Sonraki Doz");
        Grid.RowCellStyle += Grid_RowCellStyle;
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new AsiKaydiDuzenleForm(kayitId);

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
