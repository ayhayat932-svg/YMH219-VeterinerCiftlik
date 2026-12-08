using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public partial class AsiKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly AsiKaydiServisi _servis = new();

    public AsiKaydiDuzenleForm() : this(null) { }

    public AsiKaydiDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        // Daha önce girilen aşı adları yazarken önerilir; aynı aşı farklı yazılıp doz takibi bozulmasın.
        txtAsiAdi.MaskBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txtAsiAdi.MaskBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
        txtAsiAdi.MaskBox.AutoCompleteCustomSource.AddRange(_servis.AsiAdlari().ToArray());

        AsiKaydi? kayit = KayitId is int id ? _servis.Getir(id) : null;
        lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(kayit?.HayvanId);

        if (kayit is null)
        {
            Text = "Yeni Aşı Kaydı";
            dtTarih.EditValue = DateTime.Today;
            return;
        }

        Text = "Aşı Kaydı Düzenle";
        lkpHayvan.EditValue = kayit.HayvanId;
        txtAsiAdi.Text = kayit.AsiAdi;
        dtTarih.EditValue = kayit.Tarih;
        dtSonrakiAsiTarihi.EditValue = kayit.SonrakiAsiTarihi;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new AsiKaydi { Id = KayitId ?? 0 };
        Aktar(lkpHayvan, () => kayit.HayvanId = SecilenId(lkpHayvan, "Hayvan"));
        Aktar(txtAsiAdi, () => kayit.AsiAdi = txtAsiAdi.Text);
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Aşı tarihi boş bırakılamaz."));
        Aktar(dtSonrakiAsiTarihi, () => kayit.SonrakiAsiTarihi = dtSonrakiAsiTarihi.EditValue as DateTime?);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((AsiKaydi)kayit);
}
