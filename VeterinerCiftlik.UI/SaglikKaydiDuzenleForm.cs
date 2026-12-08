using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public partial class SaglikKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly SaglikKaydiServisi _servis = new();

    public SaglikKaydiDuzenleForm() : this(null) { }

    public SaglikKaydiDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        SaglikKaydi? kayit = KayitId is int id ? _servis.Getir(id) : null;
        lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(kayit?.HayvanId);

        if (kayit is null)
        {
            Text = "Yeni Sağlık Kaydı";
            dtTarih.EditValue = DateTime.Today;
            return;
        }

        Text = "Sağlık Kaydı Düzenle";
        lkpHayvan.EditValue = kayit.HayvanId;
        dtTarih.EditValue = kayit.Tarih;
        memBelirti.Text = kayit.Belirti;
        memTeshis.Text = kayit.Teshis;
        memTedavi.Text = kayit.Tedavi;
        memNot.Text = kayit.Not;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new SaglikKaydi { Id = KayitId ?? 0 };
        Aktar(lkpHayvan, () => kayit.HayvanId = SecilenId(lkpHayvan, "Hayvan"));
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(memBelirti, () => kayit.Belirti = memBelirti.Text);
        Aktar(memTeshis, () => kayit.Teshis = memTeshis.Text);
        Aktar(memTedavi, () => kayit.Tedavi = memTedavi.Text);
        Aktar(memNot, () => kayit.Not = memNot.Text);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((SaglikKaydi)kayit);
}
