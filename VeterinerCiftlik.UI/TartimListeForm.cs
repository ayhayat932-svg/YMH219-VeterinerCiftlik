using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tartım listesi. Üstteki "Kategori" seçimiyle sadece o kategorideki hayvanların tartımları listelenir;
/// hayvan sütununun başlığı kategoriye uyar (Küpe No / Kümes / Sürü / Adı).
/// </summary>
public class TartimListeForm : ListeFormTemel
{
    private readonly TartimServisi _servis = new();
    private readonly ImageComboBoxEdit _cmbKategori = new();
    private readonly GridColumn _colHayvan, _colKilo, _colOncekiKilo;

    public TartimListeForm()
    {
        Text = "Tartımlar";
        TarihSutunuEkle("Tarih", "Tarih");
        _colHayvan = SutunEkle("Hayvan.KupeNo", "Hayvan / Sürü");
        _colKilo = SutunEkle("Kilo", "Canlı Ağırlık", "{0:n2} kg");
        _colOncekiKilo = SutunEkle("OncekiKilo", "Önceki Ağırlık", "{0:n2} kg");
        SutunEkle("GunlukArtis", "Günlük Artış", "{0:n3} kg/gün")
            .Summary.Add(SummaryItemType.Average, "GunlukArtis", "Ort: {0:n3} kg/gün");

        _cmbKategori.Name = "cmbKategori";
        _cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        _cmbKategori.Properties.NullText = "Tüm tartımlar";
        _cmbKategori.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear) { ToolTip = "Filtreyi kaldır" });
        _cmbKategori.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
                _cmbKategori.EditValue = null;
        };
        _cmbKategori.EditValueChanged += (_, _) =>
        {
            SutunlariKategoriyeGoreDuzenle();
            Yenile();
        };
        UstPaneleEkle("Kategori:", _cmbKategori);
    }

    private HayvanKategorisi? SeciliKategori => _cmbKategori.EditValue as HayvanKategorisi?;

    private void SutunlariKategoriyeGoreDuzenle()
    {
        HayvanKategorisi? k = SeciliKategori;
        bool suru = k?.SuruOlarakTutulurMu() == true;

        _colHayvan.Caption = k?.KimlikEtiketi() ?? "Hayvan / Sürü";
        // Kanatlı sürüde tek tek tartılmaz, hayvan başı ortalama girilir.
        _colKilo.Caption = suru ? "Ort. Ağırlık (hayvan başı)" : "Canlı Ağırlık";
        _colOncekiKilo.Caption = suru ? "Önceki Ort. Ağırlık" : "Önceki Ağırlık";
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() =>
        SeciliKategori is HayvanKategorisi k ? _servis.KategoriyeGoreListele(k) : _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        new TartimDuzenleForm(kayitId, kayitId is null ? SeciliKategori : null);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
