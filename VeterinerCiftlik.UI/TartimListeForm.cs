using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tartım ekranı adım adım çalışır:
/// 1) Kategori seçilir, 2) yanında çıkan kutudan hayvan seçilir (büyükbaş / küçükbaşta küpe no,
/// kanatlıda kümes / sürü, atta adı), 3) altta o hayvanın tartımları listelenir.
/// "Yeni" seçili hayvana tartım ekler; formda hayvan sorulmaz.
/// </summary>
public class TartimListeForm : ListeFormTemel
{
    private readonly TartimServisi _servis = new();
    private readonly ImageComboBoxEdit _cmbKategori = new();
    private readonly LookUpEdit _lkpHayvan = new();
    private readonly LabelControl _lblHayvan;
    private readonly GridColumn _colKilo, _colOncekiKilo;

    public TartimListeForm()
    {
        Text = "Tartımlar";
        TarihSutunuEkle("Tarih", "Tarih");
        _colKilo = SutunEkle("Kilo", "Canlı Ağırlık", "{0:n2} kg");
        _colOncekiKilo = SutunEkle("OncekiKilo", "Önceki Ağırlık", "{0:n2} kg");
        SutunEkle("GunlukArtis", "Günlük Artış", "{0:n3} kg/gün")
            .Summary.Add(SummaryItemType.Average, "GunlukArtis", "Ort: {0:n3} kg/gün");

        // 1) Kategori
        _cmbKategori.Name = "cmbKategori";
        _cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        _cmbKategori.Properties.NullText = "Seçiniz";
        _cmbKategori.EditValueChanged += (_, _) => KategoriDegisti();
        UstPaneleEkle("Kategori:", _cmbKategori, 180);

        // 2) Hayvan: küpe no / kümes / ad (kategori seçilince görünür)
        _lkpHayvan.Name = "lkpHayvan";
        _lkpHayvan.Properties.ValueMember = "Id";
        _lkpHayvan.Properties.DisplayMember = "KupeNo";
        _lkpHayvan.Properties.NullText = "Seçiniz";
        _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("KupeNo", "Küpe No"));
        _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("Irk", "Irk"));
        _lkpHayvan.Properties.SearchMode = SearchMode.AutoFilter; // Küpe no yazarak da bulunur.
        _lkpHayvan.EditValueChanged += (_, _) => Yenile();
        _lblHayvan = UstPaneleEkle("Küpe No:", _lkpHayvan, 200);

        KategoriDegisti();
    }

    private HayvanKategorisi? SeciliKategori => _cmbKategori.EditValue as HayvanKategorisi?;

    private int? SeciliHayvanId => _lkpHayvan.EditValue as int?;

    protected override bool YeniEklenebilir => SeciliHayvanId is not null;

    /// <summary>Hayvan kutusu kategoriye göre adlanır ve sadece o kategorideki hayvanları listeler.</summary>
    private void KategoriDegisti()
    {
        HayvanKategorisi? k = SeciliKategori;
        bool suru = k?.SuruOlarakTutulurMu() == true;
        string kimlik = k?.KimlikEtiketi() ?? "Küpe No";

        _lblHayvan.Text = kimlik + ":";
        _lkpHayvan.Properties.Columns["KupeNo"].Caption = kimlik;
        _lblHayvan.Visible = _lkpHayvan.Visible = k is not null;

        // Kanatlı sürüde tek tek tartılmaz, hayvan başı ortalama girilir.
        _colKilo.Caption = suru ? "Ort. Ağırlık (hayvan başı)" : "Canlı Ağırlık";
        _colOncekiKilo.Caption = suru ? "Önceki Ort. Ağırlık" : "Önceki Ağırlık";

        if (DesignMode)
            return;

        HayvanListesiniDoldur();
        if (SeciliHayvanId is null)
            Yenile(); // Hayvan zaten boşsa EditValueChanged çalışmaz; yönlendirme yazısı yine güncellensin.
        else
            _lkpHayvan.EditValue = null; // Başka kategorinin hayvanı kalmasın (Yenile'yi bu tetikler).
    }

    private void HayvanListesiniDoldur()
    {
        if (SeciliKategori is not HayvanKategorisi k)
        {
            _lkpHayvan.Properties.DataSource = null;
            return;
        }

        _lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(SeciliHayvanId)
            .Where(h => h.HayvanTuru.Kategori == k)
            .OrderBy(h => h.KupeNo)
            .ToList();
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir()
    {
        if (SeciliHayvanId is not int hayvanId)
        {
            ListeYerineBilgiGoster(SeciliKategori is HayvanKategorisi k
                ? $"Tartımları görmek için yukarıdan {k.KimlikEtiketi().ToLower()} seçin."
                : "Önce yukarıdan hayvan kategorisini seçin.");
            return Array.Empty<BaseEntity>();
        }

        ListeYerineBilgiGoster(null);
        return _servis.HayvanaGoreListele(hayvanId);
    }

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        new TartimDuzenleForm(kayitId, SeciliHayvanId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
