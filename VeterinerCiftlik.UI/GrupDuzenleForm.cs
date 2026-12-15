using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public partial class GrupDuzenleForm : DuzenlemeFormTemel
{
    private readonly GrupServisi _servis = new();

    public GrupDuzenleForm() : this(null) { }

    public GrupDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        cmbAmac.Properties.Items.AddEnum(typeof(GrupAmaci));
        lkpTur.EditValueChanged += (_, _) => RasyonListesiniDaralt();
    }

    protected override void FormuHazirla()
    {
        lkpTur.Properties.DataSource = new HayvanTuruServisi().Listele();
        lkpPadok.Properties.DataSource = new PadokServisi().Listele();
        lkpRasyon.Properties.DataSource = new RasyonServisi().Listele();

        if (KayitId is not int id)
        {
            Text = "Yeni Grup";
            cmbAmac.EditValue = GrupAmaci.Besi;
            return;
        }

        Grup grup = _servis.Getir(id);
        Text = $"Grup Düzenle - {grup.Ad}";
        txtAd.Text = grup.Ad;
        lkpTur.EditValue = grup.HayvanTuruId; // Rasyon listesini de türe göre daraltır.
        cmbAmac.EditValue = grup.Amac;
        lkpPadok.EditValue = grup.PadokId;
        lkpRasyon.EditValue = grup.RasyonId;
    }

    protected override BaseEntity FormdanOku()
    {
        var grup = new Grup { Id = KayitId ?? 0 };
        Aktar(txtAd, () => grup.Ad = txtAd.Text);
        Aktar(lkpTur, () => grup.HayvanTuruId = SecilenId(lkpTur, "Hayvan türü"));
        Aktar(cmbAmac, () => grup.Amac = (GrupAmaci)cmbAmac.EditValue);
        Aktar(lkpPadok, () => grup.PadokId = lkpPadok.EditValue as int?);
        Aktar(lkpRasyon, () => grup.RasyonId = lkpRasyon.EditValue as int?);
        return grup;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Grup)kayit);

    /// <summary>Tür seçilince sadece o türe uygun rasyonlar listelenir (tavuk grubuna at rasyonu seçilemesin).</summary>
    private void RasyonListesiniDaralt()
    {
        if (DesignMode)
            return;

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
