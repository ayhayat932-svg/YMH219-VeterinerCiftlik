using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public partial class HayvanDuzenleForm : DuzenlemeFormTemel
{
    private readonly HayvanServisi _servis = new();

    public HayvanDuzenleForm() : this(null) { }

    public HayvanDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();

        // Enum değerlerini [Display] adlarıyla listeye ekler.
        cmbCinsiyet.Properties.Items.AddEnum(typeof(Cinsiyet));
        cmbDurum.Properties.Items.AddEnum(typeof(HayvanDurumu));
        dtDogumTarihi.Properties.MaxValue = DateTime.Today;
        dtGirisTarihi.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        lkpTur.Properties.DataSource = new HayvanTuruServisi().Listele();

        if (KayitId is not int id)
        {
            Text = "Yeni Hayvan";
            cmbCinsiyet.EditValue = Cinsiyet.Disi;
            cmbDurum.EditValue = HayvanDurumu.Aktif;
            dtGirisTarihi.EditValue = DateTime.Today;
            return;
        }

        Hayvan hayvan = _servis.Getir(id);
        Text = $"Hayvan Düzenle - {hayvan.KupeNo}";
        txtKupeNo.Text = hayvan.KupeNo;
        lkpTur.EditValue = hayvan.HayvanTuruId; // Grup ve anne listelerini de doldurur (LkpTur_EditValueChanged).
        txtIrk.Text = hayvan.Irk;
        cmbCinsiyet.EditValue = hayvan.Cinsiyet;
        dtDogumTarihi.EditValue = hayvan.DogumTarihi;
        dtGirisTarihi.EditValue = hayvan.GirisTarihi;
        spnGirisKilosu.Value = hayvan.GirisKilosu;
        cmbDurum.EditValue = hayvan.Durum;
        lkpGrup.EditValue = hayvan.GrupId;
        lkpAnne.EditValue = hayvan.AnneId;
    }

    protected override BaseEntity FormdanOku()
    {
        var hayvan = new Hayvan { Id = KayitId ?? 0 };

        Aktar(txtKupeNo, () => hayvan.KupeNo = txtKupeNo.Text);
        Aktar(lkpTur, () => hayvan.HayvanTuruId = SecilenId(lkpTur, "Hayvan türü"));
        Aktar(txtIrk, () => hayvan.Irk = txtIrk.Text);
        Aktar(cmbCinsiyet, () => hayvan.Cinsiyet = (Cinsiyet)cmbCinsiyet.EditValue);
        Aktar(dtDogumTarihi, () => hayvan.DogumTarihi = dtDogumTarihi.EditValue as DateTime?);
        Aktar(dtGirisTarihi, () => hayvan.GirisTarihi = dtGirisTarihi.EditValue as DateTime?
            ?? throw new ArgumentException("Giriş tarihi boş bırakılamaz."));
        Aktar(spnGirisKilosu, () => hayvan.GirisKilosu = spnGirisKilosu.Value);
        Aktar(cmbDurum, () => hayvan.Durum = (HayvanDurumu)cmbDurum.EditValue);
        Aktar(lkpGrup, () => hayvan.GrupId = lkpGrup.EditValue as int?);
        Aktar(lkpAnne, () => hayvan.AnneId = lkpAnne.EditValue as int?);

        return hayvan;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Hayvan)kayit);

    // ---- Olaylar ----

    /// <summary>Grup ve anne seçenekleri türe bağlıdır; tür değişince listeler yenilenir.</summary>
    private void LkpTur_EditValueChanged(object sender, EventArgs e)
    {
        lkpGrup.EditValue = null;
        lkpAnne.EditValue = null;

        if (lkpTur.EditValue is not int turId)
            return;

        try
        {
            lkpGrup.Properties.DataSource = new GrupServisi().TureGoreListele(turId);
            lkpAnne.Properties.DataSource = _servis.AnneAdaylariniListele(turId, KayitId ?? 0);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    /// <summary>Satılan ya da ölen hayvan bir grupta olamaz.</summary>
    private void CmbDurum_EditValueChanged(object sender, EventArgs e)
    {
        bool aktif = cmbDurum.EditValue is HayvanDurumu.Aktif;
        lkpGrup.Enabled = aktif;
        if (!aktif)
            lkpGrup.EditValue = null;
    }
}
