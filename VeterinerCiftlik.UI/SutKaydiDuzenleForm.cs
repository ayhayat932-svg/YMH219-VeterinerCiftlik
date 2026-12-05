using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public partial class SutKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly SutKaydiServisi _servis = new();

    public SutKaydiDuzenleForm() : this(null) { }

    public SutKaydiDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        SutKaydi? kayit = KayitId is int id ? _servis.Getir(id) : null;
        lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(kayit?.HayvanId, sadeceDisiler: true);

        if (kayit is null)
        {
            Text = "Yeni Süt Kaydı";
            dtTarih.EditValue = DateTime.Today;
            return;
        }

        Text = "Süt Kaydı Düzenle";
        lkpHayvan.EditValue = kayit.HayvanId;
        dtTarih.EditValue = kayit.Tarih;
        spnSabahLt.Value = kayit.SabahLt;
        spnAksamLt.Value = kayit.AksamLt;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new SutKaydi { Id = KayitId ?? 0 };
        Aktar(lkpHayvan, () => kayit.HayvanId = SecilenId(lkpHayvan, "Hayvan"));
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(spnSabahLt, () => kayit.SabahLt = spnSabahLt.Value);
        Aktar(spnAksamLt, () => kayit.AksamLt = spnAksamLt.Value);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((SutKaydi)kayit);
}
