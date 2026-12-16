using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Grup listesi. Üstteki "Kategori" seçimiyle sadece o kategorideki hayvanların grupları listelenir;
/// kategori seçiliyken "Yeni" o kategoride grup açar.
/// </summary>
public class GrupListeForm : ListeFormTemel
{
    private readonly GrupServisi _servis = new();
    private readonly ImageComboBoxEdit _cmbKategori = new();
    private readonly GridColumn _colKategori;

    public GrupListeForm()
    {
        Text = "Gruplar";
        SutunEkle("Ad", "Grup Amacı");
        EnumSutunuEkle<HayvanKategorisi>("HayvanTuru.Kategori", "Kategori");
        _colKategori = Grid.Columns["HayvanTuru.Kategori"];
        SutunEkle("HayvanTuru.Ad", "Tür");
        SutunEkle("Padok.Ad", "Padok");
        SutunEkle("Rasyon.Ad", "Rasyon");
        SutunEkle("HayvanSayisi", "Hayvan Sayısı");

        _cmbKategori.Name = "cmbKategori";
        _cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        _cmbKategori.Properties.NullText = "Tüm gruplar";
        _cmbKategori.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear) { ToolTip = "Filtreyi kaldır" });
        _cmbKategori.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
                _cmbKategori.EditValue = null;
        };
        _cmbKategori.EditValueChanged += (_, _) =>
        {
            _colKategori.Visible = SeciliKategori is null; // Filtre seçiliyken hepsi aynı kategori.
            if (_colKategori.Visible)
                _colKategori.VisibleIndex = 1;
            Yenile();
        };
        UstPaneleEkle("Kategori:", _cmbKategori);
    }

    private HayvanKategorisi? SeciliKategori => _cmbKategori.EditValue as HayvanKategorisi?;

    protected override IReadOnlyList<BaseEntity> VerileriGetir() =>
        SeciliKategori is HayvanKategorisi k ? _servis.KategoriyeGoreListele(k) : _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        new GrupDuzenleForm(kayitId, kayitId is null ? SeciliKategori : null);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
