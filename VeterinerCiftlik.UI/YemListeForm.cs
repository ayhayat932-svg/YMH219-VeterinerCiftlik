using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Yem listesi. Üstteki "Hayvan türü" seçimiyle o türe verilebilecek bütün yemler
/// (türe özel olanlar + ortak yemler) listelenir; boş bırakılırsa bütün yemler görünür.
/// </summary>
public class YemListeForm : ListeFormTemel
{
    private readonly YemServisi _servis = new();
    private readonly LookUpEdit _lkpHayvanTuru = new();
    private bool _filtreGuncelleniyor;

    public YemListeForm()
    {
        Text = "Yemler";
        SutunEkle("Ad", "Yem Adı");
        EnumSutunuEkle<YemTuru>("Tur", "Tür");
        SutunEkle("HayvanTuruAdi", "Hayvan Türü");
        SutunEkle("BirimFiyat", "Kg Fiyatı", "{0:n2} TL");
        SutunEkle("Stok", "Stok", "{0:n2} kg");

        _lkpHayvanTuru.Name = "lkpHayvanTuru";
        _lkpHayvanTuru.Properties.DisplayMember = "Ad";
        _lkpHayvanTuru.Properties.ValueMember = "Id";
        _lkpHayvanTuru.Properties.NullText = "Tüm yemler";
        _lkpHayvanTuru.Properties.ShowHeader = false;
        _lkpHayvanTuru.Properties.ShowFooter = false;
        _lkpHayvanTuru.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Hayvan Türü"));
        _lkpHayvanTuru.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear) { ToolTip = "Filtreyi kaldır" });
        _lkpHayvanTuru.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
                _lkpHayvanTuru.EditValue = null;
        };
        _lkpHayvanTuru.EditValueChanged += (_, _) =>
        {
            if (!_filtreGuncelleniyor)
                Yenile();
        };
        UstPaneleEkle("Hayvan türü:", _lkpHayvanTuru);
    }

    /// <summary>Seçili tür; yeni yem eklenirken forma varsayılan olarak verilir.</summary>
    private int? SeciliTurId => _lkpHayvanTuru.EditValue as int?;

    protected override IReadOnlyList<BaseEntity> VerileriGetir()
    {
        TurListesiniGuncelle();
        return SeciliTurId is int turId ? _servis.TureUygunlar(turId) : _servis.Listele();
    }

    /// <summary>
    /// Başka sekmede yeni tür eklenmiş olabilir; her yenilemede tür listesi tazelenir.
    /// Seçili tür silinmişse filtre kaldırılır.
    /// </summary>
    private void TurListesiniGuncelle()
    {
        List<HayvanTuru> turler = new HayvanTuruServisi().Listele();
        _filtreGuncelleniyor = true;
        try
        {
            _lkpHayvanTuru.Properties.DataSource = turler;
            if (SeciliTurId is int turId && !turler.Any(t => t.Id == turId))
                _lkpHayvanTuru.EditValue = null;
        }
        finally
        {
            _filtreGuncelleniyor = false;
        }
    }

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        new YemDuzenleForm(kayitId, kayitId is null ? SeciliTurId : null);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
