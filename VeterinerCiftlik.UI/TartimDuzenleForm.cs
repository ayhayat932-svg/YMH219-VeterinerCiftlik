using DevExpress.XtraLayout.Utils;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tartım kaydı. Önce kategori seçilir; hayvan listesinde sadece o kategoride kayıtlı hayvanlar çıkar
/// ve hayvan kimliğiyle seçilir: büyükbaş / küçükbaşta küpe no, kanatlıda kümes / sürü, atta adı.
/// </summary>
public partial class TartimDuzenleForm : DuzenlemeFormTemel
{
    private readonly TartimServisi _servis = new();

    /// <summary>Yeni tartımda önceden seçili gelecek kategori (tartım listesindeki filtre).</summary>
    private readonly HayvanKategorisi? _varsayilanKategori;

    private List<Hayvan> _hayvanlar = new();

    public TartimDuzenleForm() : this(null) { }

    public TartimDuzenleForm(int? kayitId, HayvanKategorisi? varsayilanKategori = null) : base(kayitId)
    {
        InitializeComponent();
        _varsayilanKategori = varsayilanKategori;
        cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        cmbKategori.Properties.NullText = "Seçiniz";
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    private HayvanKategorisi? SeciliKategori => cmbKategori.EditValue as HayvanKategorisi?;

    protected override void FormuHazirla()
    {
        Tartim? tartim = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanlar = HayvanSecimi.Listele(tartim?.HayvanId); // Türüyle gelir; kategori türden okunur.
        lkpHayvan.Properties.DataSource = _hayvanlar;

        if (tartim is null)
        {
            Text = "Yeni Tartım";
            dtTarih.EditValue = DateTime.Today;
            cmbKategori.EditValue = _varsayilanKategori; // Hayvan listesini kategoriye göre daraltır.
            FormuKategoriyeGoreDuzenle();
            return;
        }

        Text = "Tartım Düzenle";
        cmbKategori.EditValue = _hayvanlar.FirstOrDefault(h => h.Id == tartim.HayvanId)?.HayvanTuru.Kategori;
        lkpHayvan.EditValue = tartim.HayvanId;
        dtTarih.EditValue = tartim.Tarih;
        spnKilo.Value = tartim.Kilo;
    }

    protected override BaseEntity FormdanOku()
    {
        var tartim = new Tartim { Id = KayitId ?? 0 };
        // Kategori ayrıca saklanmaz, hayvandan gelir; burada sadece seçilmiş olması istenir.
        Aktar(cmbKategori, () => _ = SeciliKategori ?? throw new ArgumentException("Kategori seçilmelidir."));
        Aktar(lkpHayvan, () => tartim.HayvanId = SecilenId(lkpHayvan, "Hayvan"));
        Aktar(dtTarih, () => tartim.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(spnKilo, () => tartim.Kilo = spnKilo.Value);
        return tartim;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Tartim)kayit);

    /// <summary>
    /// Hayvan listesi seçilen kategoriye daralır; etiket ve sütun başlığı kategorinin kimliğini söyler
    /// (Küpe No / Kümes / Sürü / Adı). Kanatlı sürüde ağırlık hayvan başı ortalamadır.
    /// </summary>
    private void FormuKategoriyeGoreDuzenle()
    {
        HayvanKategorisi? kategori = SeciliKategori;

        List<Hayvan> liste = kategori is HayvanKategorisi k ? _hayvanlar.Where(h => h.HayvanTuru.Kategori == k).ToList() : _hayvanlar;
        lkpHayvan.Properties.DataSource = liste;
        if (lkpHayvan.EditValue is int hayvanId && !liste.Any(h => h.Id == hayvanId))
            lkpHayvan.EditValue = null;

        string kimlik = kategori?.KimlikEtiketi() ?? "Hayvan / Sürü";
        itemHayvan.Text = kimlik + " *";
        lkpHayvan.Properties.Columns["KupeNo"].Caption = kimlik;

        itemKilo.Text = kategori?.SuruOlarakTutulurMu() == true
            ? "Ortalama Ağırlık (kg / hayvan) *"
            : "Canlı Ağırlık (kg) *";

        AlanlariSirayaGoreGoster();
    }

    /// <summary>
    /// Form adım adım açılır: önce sadece kategori; kategori seçilince hayvan (küpe no / kümes / ad);
    /// hayvan seçilince tarih ve ağırlık. Ekranda o an gereken alanlar görünür.
    /// </summary>
    private void AlanlariSirayaGoreGoster()
    {
        bool kategoriVar = SeciliKategori is not null;
        bool hayvanVar = lkpHayvan.EditValue is int;

        itemHayvan.Visibility = kategoriVar ? LayoutVisibility.Always : LayoutVisibility.Never;
        itemTarih.Visibility = hayvanVar ? LayoutVisibility.Always : LayoutVisibility.Never;
        itemKilo.Visibility = hayvanVar ? LayoutVisibility.Always : LayoutVisibility.Never;
    }

    // ---- Olaylar ----

    private void CmbKategori_EditValueChanged(object sender, EventArgs e)
    {
        FormuKategoriyeGoreDuzenle();
        if (SeciliKategori is not null && lkpHayvan.EditValue is null)
            BeginInvoke(() => lkpHayvan.Focus()); // Sıradaki adım: hayvanı seç.
    }

    /// <summary>Kategori seçilmeden hayvan seçildiyse kategori hayvandan gelir; ardından tarih ve ağırlık açılır.</summary>
    private void LkpHayvan_EditValueChanged(object sender, EventArgs e)
    {
        if (lkpHayvan.GetSelectedDataRow() is Hayvan hayvan && !Equals(cmbKategori.EditValue, hayvan.HayvanTuru.Kategori))
            cmbKategori.EditValue = hayvan.HayvanTuru.Kategori;

        AlanlariSirayaGoreGoster();
        if (lkpHayvan.EditValue is int && KayitId is null)
            BeginInvoke(() => spnKilo.Focus()); // Tarih bugün gelir; sıradaki adım: ağırlık.
    }
}
