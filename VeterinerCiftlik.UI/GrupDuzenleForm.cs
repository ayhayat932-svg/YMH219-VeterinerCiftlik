using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Grup kaydı. Önce hayvan kategorisi seçilir; tür listesi o kategoriye, rasyon listesi seçilen türe göre daralır.
/// "Grup Amacı" grubun adıdır (ör. "Besi Sığırları"); "Amaç Türü" (Besi, Sağmal...) uyarı kurallarında kullanılır.
/// </summary>
public partial class GrupDuzenleForm : DuzenlemeFormTemel
{
    private readonly GrupServisi _servis = new();

    /// <summary>Yeni grupta önceden seçili gelecek kategori (grup listesindeki filtre).</summary>
    private readonly HayvanKategorisi? _varsayilanKategori;

    private List<HayvanTuru> _turler = new();

    public GrupDuzenleForm() : this(null) { }

    public GrupDuzenleForm(int? kayitId, HayvanKategorisi? varsayilanKategori = null) : base(kayitId)
    {
        InitializeComponent();
        _varsayilanKategori = varsayilanKategori;
        cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        cmbKategori.Properties.NullText = "Seçiniz";
        cmbAmac.Properties.Items.AddEnum(typeof(GrupAmaci));
    }

    private HayvanKategorisi? SeciliKategori => cmbKategori.EditValue as HayvanKategorisi?;

    protected override void FormuHazirla()
    {
        _turler = new HayvanTuruServisi().Listele();
        lkpTur.Properties.DataSource = _turler;
        lkpPadok.Properties.DataSource = new PadokServisi().Listele();
        lkpRasyon.Properties.DataSource = new RasyonServisi().Listele();

        if (KayitId is not int id)
        {
            Text = "Yeni Grup";
            cmbAmac.EditValue = GrupAmaci.Besi;
            cmbKategori.EditValue = _varsayilanKategori; // Tür listesini kategoriye göre daraltır.
            return;
        }

        Grup grup = _servis.Getir(id);
        Text = $"Grup Düzenle - {grup.Ad}";
        cmbKategori.EditValue = _turler.FirstOrDefault(t => t.Id == grup.HayvanTuruId)?.Kategori;
        lkpTur.EditValue = grup.HayvanTuruId; // Rasyon listesini de türe göre daraltır.
        txtAd.Text = grup.Ad;
        cmbAmac.EditValue = grup.Amac;
        lkpPadok.EditValue = grup.PadokId;
        lkpRasyon.EditValue = grup.RasyonId;
    }

    protected override BaseEntity FormdanOku()
    {
        var grup = new Grup { Id = KayitId ?? 0 };
        // Kategori ayrıca saklanmaz, seçilen türden gelir; burada sadece seçilmiş olması istenir.
        Aktar(cmbKategori, () => _ = SeciliKategori ?? throw new ArgumentException("Kategori seçilmelidir."));
        Aktar(lkpTur, () => grup.HayvanTuruId = SecilenId(lkpTur, "Hayvan türü"));
        Aktar(txtAd, () => grup.Ad = txtAd.Text);
        Aktar(cmbAmac, () => grup.Amac = (GrupAmaci)cmbAmac.EditValue);
        Aktar(lkpPadok, () => grup.PadokId = lkpPadok.EditValue as int?);
        Aktar(lkpRasyon, () => grup.RasyonId = lkpRasyon.EditValue as int?);
        return grup;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Grup)kayit);

    // ---- Olaylar ----

    /// <summary>Kategori seçilince tür listesi o kategorideki türlere daralır.</summary>
    private void CmbKategori_EditValueChanged(object sender, EventArgs e)
    {
        List<HayvanTuru> turler = SeciliKategori is HayvanKategorisi k ? _turler.Where(t => t.Kategori == k).ToList() : _turler;
        lkpTur.Properties.DataSource = turler;
        if (lkpTur.EditValue is int turId && !turler.Any(t => t.Id == turId))
            lkpTur.EditValue = null;
    }

    /// <summary>
    /// Tür seçilince sadece o türe uygun rasyonlar listelenir (tavuk grubuna sığır rasyonu seçilemesin).
    /// Kategori seçilmeden tür seçildiyse kategori türden gelir.
    /// </summary>
    private void LkpTur_EditValueChanged(object sender, EventArgs e)
    {
        if (DesignMode)
            return;

        if (lkpTur.EditValue is int secilen
            && _turler.FirstOrDefault(t => t.Id == secilen)?.Kategori is HayvanKategorisi turunKategorisi
            && !Equals(cmbKategori.EditValue, turunKategorisi))
            cmbKategori.EditValue = turunKategorisi;

        try
        {
            var servis = new RasyonServisi();
            List<Rasyon> rasyonlar = lkpTur.EditValue is int turId ? servis.TureUygunlar(turId) : servis.Listele();
            lkpRasyon.Properties.DataSource = rasyonlar;

            if (lkpRasyon.EditValue is int rasyonId && !rasyonlar.Any(r => r.Id == rasyonId))
                lkpRasyon.EditValue = null;
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }
}
