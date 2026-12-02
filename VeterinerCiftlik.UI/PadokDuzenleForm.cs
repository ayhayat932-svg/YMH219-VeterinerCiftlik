using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public partial class PadokDuzenleForm : DuzenlemeFormTemel
{
    private readonly PadokServisi _servis = new();

    public PadokDuzenleForm() : this(null) { }

    public PadokDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
    }

    protected override void FormuHazirla()
    {
        if (KayitId is not int id)
        {
            Text = "Yeni Padok";
            return;
        }

        Padok padok = _servis.Getir(id);
        Text = $"Padok Düzenle - {padok.Ad}";
        txtAd.Text = padok.Ad;
        spnKapasite.Value = padok.Kapasite;
    }

    protected override BaseEntity FormdanOku()
    {
        var padok = new Padok { Id = KayitId ?? 0 };
        Aktar(txtAd, () => padok.Ad = txtAd.Text);
        Aktar(spnKapasite, () => padok.Kapasite = (int)spnKapasite.Value);
        return padok;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Padok)kayit);
}
