using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public partial class YemDuzenleForm : DuzenlemeFormTemel
{
    private readonly YemServisi _servis = new();

    /// <summary>Yeni yemde önceden seçili gelecek kategori (yem listesindeki filtre).</summary>
    private readonly HayvanKategorisi? _varsayilanKategori;

    public YemDuzenleForm() : this(null) { }

    public YemDuzenleForm(int? kayitId, HayvanKategorisi? varsayilanKategori = null) : base(kayitId)
    {
        InitializeComponent();
        cmbTur.Properties.Items.AddEnum(typeof(YemTuru));
        cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        _varsayilanKategori = varsayilanKategori;
    }

    protected override void FormuHazirla()
    {
        if (KayitId is not int id)
        {
            Text = "Yeni Yem";
            cmbTur.EditValue = YemTuru.Kaba;
            cmbKategori.EditValue = _varsayilanKategori; // Kullanıcı temizleyip ortak yem yapabilir.
            return;
        }

        Yem yem = _servis.Getir(id);
        Text = $"Yem Düzenle - {yem.Ad}";
        txtAd.Text = yem.Ad;
        cmbTur.EditValue = yem.Tur;
        cmbKategori.EditValue = yem.Kategori;
        spnBirimFiyat.Value = yem.BirimFiyat;
        spnStok.Value = yem.Stok;
    }

    protected override BaseEntity FormdanOku()
    {
        var yem = new Yem { Id = KayitId ?? 0 };
        Aktar(txtAd, () => yem.Ad = txtAd.Text);
        Aktar(cmbTur, () => yem.Tur = (YemTuru)cmbTur.EditValue);
        Aktar(cmbKategori, () => yem.Kategori = cmbKategori.EditValue as HayvanKategorisi?); // Boş = ortak yem.
        Aktar(spnBirimFiyat, () => yem.BirimFiyat = spnBirimFiyat.Value);
        Aktar(spnStok, () => yem.Stok = spnStok.Value);
        return yem;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Yem)kayit);
}
