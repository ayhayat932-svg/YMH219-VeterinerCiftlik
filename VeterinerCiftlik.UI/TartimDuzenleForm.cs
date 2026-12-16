using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public partial class TartimDuzenleForm : DuzenlemeFormTemel
{
    private readonly TartimServisi _servis = new();

    public TartimDuzenleForm() : this(null) { }

    public TartimDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        dtTarih.Properties.MaxValue = DateTime.Today;

        // Kanatlı sürüde tek tek tartılmaz: birkaç hayvan tartılıp hayvan başı ortalama girilir.
        lkpHayvan.EditValueChanged += (_, _) =>
            itemKilo.Text = lkpHayvan.GetSelectedDataRow() is Hayvan { Adet: > 1 }
                ? "Ortalama Ağırlık (kg / hayvan) *"
                : "Canlı Ağırlık (kg) *";
    }

    protected override void FormuHazirla()
    {
        Tartim? tartim = KayitId is int id ? _servis.Getir(id) : null;
        lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(tartim?.HayvanId);

        if (tartim is null)
        {
            Text = "Yeni Tartım";
            dtTarih.EditValue = DateTime.Today;
            return;
        }

        Text = "Tartım Düzenle";
        lkpHayvan.EditValue = tartim.HayvanId;
        dtTarih.EditValue = tartim.Tarih;
        spnKilo.Value = tartim.Kilo;
    }

    protected override BaseEntity FormdanOku()
    {
        var tartim = new Tartim { Id = KayitId ?? 0 };
        Aktar(lkpHayvan, () => tartim.HayvanId = SecilenId(lkpHayvan, "Hayvan"));
        Aktar(dtTarih, () => tartim.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(spnKilo, () => tartim.Kilo = spnKilo.Value);
        return tartim;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Tartim)kayit);
}
