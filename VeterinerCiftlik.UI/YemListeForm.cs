using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Yem listesi. Üstteki "Hayvan kategorisi" seçimiyle (Büyükbaş, Küçükbaş, Kanatlı, Tek Tırnaklı)
/// o kategorideki hayvanlara verilebilecek bütün yemler (kategoriye özel + ortak) listelenir;
/// boş bırakılırsa bütün yemler görünür.
/// </summary>
public class YemListeForm : ListeFormTemel
{
    private readonly YemServisi _servis = new();
    private readonly ImageComboBoxEdit _cmbKategori = new();

    public YemListeForm()
    {
        Text = "Yemler";
        SutunEkle("Ad", "Yem Adı");
        EnumSutunuEkle<YemTuru>("Tur", "Tür");
        SutunEkle("KategoriAdi", "Hayvan Kategorisi");
        SutunEkle("BirimFiyat", "Kg Fiyatı", "{0:n2} TL");
        SutunEkle("Stok", "Stok", "{0:n2} kg");

        _cmbKategori.Name = "cmbKategori";
        _cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        _cmbKategori.Properties.NullText = "Tüm yemler";
        _cmbKategori.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear) { ToolTip = "Filtreyi kaldır" });
        _cmbKategori.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
                _cmbKategori.EditValue = null;
        };
        _cmbKategori.EditValueChanged += (_, _) => Yenile();
        UstPaneleEkle("Hayvan kategorisi:", _cmbKategori);
    }

    private HayvanKategorisi? SeciliKategori => _cmbKategori.EditValue as HayvanKategorisi?;

    protected override IReadOnlyList<BaseEntity> VerileriGetir() =>
        SeciliKategori is HayvanKategorisi k ? _servis.KategoriyeUygunlar(k) : _servis.Listele();

    /// <summary>Stoğu biten yem kırmızı.</summary>
    protected override Color? HucreRengi(BaseEntity kayit, string alan) =>
        alan == "Stok" && kayit is Yem { Stok: <= 0 } ? Gorunum.Kotu : null;

    /// <summary>Filtre seçiliyken "Yeni": yem formunda o kategori önceden seçili gelir.</summary>
    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        new YemDuzenleForm(kayitId, kayitId is null ? SeciliKategori : null);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
