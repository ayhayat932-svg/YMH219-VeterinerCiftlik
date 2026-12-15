using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public partial class YemDuzenleForm : DuzenlemeFormTemel
{
    private readonly YemServisi _servis = new();

    /// <summary>Yeni yemde önceden seçili gelecek hayvan türü (yem listesindeki filtre).</summary>
    private readonly int? _varsayilanHayvanTuruId;

    public YemDuzenleForm() : this(null) { }

    public YemDuzenleForm(int? kayitId, int? varsayilanHayvanTuruId = null) : base(kayitId)
    {
        InitializeComponent();
        cmbTur.Properties.Items.AddEnum(typeof(YemTuru));
        _varsayilanHayvanTuruId = varsayilanHayvanTuruId;
    }

    protected override void FormuHazirla()
    {
        lkpHayvanTuru.Properties.DataSource = new HayvanTuruServisi().Listele();

        if (KayitId is not int id)
        {
            Text = "Yeni Yem";
            cmbTur.EditValue = YemTuru.Kaba;
            lkpHayvanTuru.EditValue = _varsayilanHayvanTuruId; // Kullanıcı temizleyip ortak yem yapabilir.
            return;
        }

        Yem yem = _servis.Getir(id);
        Text = $"Yem Düzenle - {yem.Ad}";
        txtAd.Text = yem.Ad;
        cmbTur.EditValue = yem.Tur;
        lkpHayvanTuru.EditValue = yem.HayvanTuruId;
        spnBirimFiyat.Value = yem.BirimFiyat;
        spnStok.Value = yem.Stok;
    }

    protected override BaseEntity FormdanOku()
    {
        var yem = new Yem { Id = KayitId ?? 0 };
        Aktar(txtAd, () => yem.Ad = txtAd.Text);
        Aktar(cmbTur, () => yem.Tur = (YemTuru)cmbTur.EditValue);
        Aktar(lkpHayvanTuru, () => yem.HayvanTuruId = lkpHayvanTuru.EditValue as int?); // Boş = tüm türler.
        Aktar(spnBirimFiyat, () => yem.BirimFiyat = spnBirimFiyat.Value);
        Aktar(spnStok, () => yem.Stok = spnStok.Value);
        return yem;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Yem)kayit);
}
