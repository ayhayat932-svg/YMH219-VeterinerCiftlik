using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public partial class HayvanTuruDuzenleForm : DuzenlemeFormTemel
{
    private readonly HayvanTuruServisi _servis = new();

    public HayvanTuruDuzenleForm() : this(null) { }

    public HayvanTuruDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
    }

    protected override void FormuHazirla()
    {
        if (KayitId is not int id)
        {
            Text = "Yeni Hayvan Türü";
            cmbKategori.EditValue = HayvanKategorisi.Buyukbas;
            return;
        }

        HayvanTuru tur = _servis.Getir(id);
        Text = $"Hayvan Türü Düzenle - {tur.Ad}";
        txtAd.Text = tur.Ad;
        cmbKategori.EditValue = tur.Kategori;
    }

    protected override BaseEntity FormdanOku()
    {
        var tur = new HayvanTuru { Id = KayitId ?? 0 };
        Aktar(txtAd, () => tur.Ad = txtAd.Text);
        Aktar(cmbKategori, () => tur.Kategori = (HayvanKategorisi)cmbKategori.EditValue);
        return tur;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((HayvanTuru)kayit);
}
