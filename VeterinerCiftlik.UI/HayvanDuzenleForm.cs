using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>Tek hayvanın bilgilerini girmek için. Ekleme ve güncelleme aynı formu kullanır.</summary>
public partial class HayvanDuzenleForm : XtraForm
{
    private readonly HayvanServisi _servis = new();
    private readonly int? _hayvanId;

    /// <summary>Kaydetme başarılıysa kaydın Id'si; liste ekranı bu satırı seçer.</summary>
    public int KaydedilenId { get; private set; }

    /// <summary>Visual Studio tasarımcısı parametresiz kurucu ister.</summary>
    public HayvanDuzenleForm() : this(null) { }

    /// <param name="hayvanId">Null ise yeni kayıt, dolu ise o hayvan düzenlenir.</param>
    public HayvanDuzenleForm(int? hayvanId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;

        // Enum değerlerini [Display] adlarıyla listeye ekler.
        cmbCinsiyet.Properties.Items.AddEnum(typeof(Cinsiyet));
        cmbDurum.Properties.Items.AddEnum(typeof(HayvanDurumu));
        dtDogumTarihi.Properties.MaxValue = DateTime.Today;
        dtGirisTarihi.Properties.MaxValue = DateTime.Today;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        try
        {
            lkpTur.Properties.DataSource = new HayvanTuruServisi().Listele();

            if (_hayvanId is int id)
                FormuDoldur(_servis.Getir(id));
            else
                YeniKayitIcinHazirla();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
            DialogResult = DialogResult.Cancel; // Veri gelmediyse form açık kalmasın.
        }
    }

    private void YeniKayitIcinHazirla()
    {
        Text = "Yeni Hayvan";
        cmbCinsiyet.EditValue = Cinsiyet.Disi;
        cmbDurum.EditValue = HayvanDurumu.Aktif;
        dtGirisTarihi.EditValue = DateTime.Today;
    }

    private void FormuDoldur(Hayvan hayvan)
    {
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

    /// <summary>
    /// Ekrandaki değerleri nesneye aktarır. Entity'nin property'si geçersiz değeri reddederse
    /// (ArgumentException) ilgili kutunun yanında kırmızı hata simgesi gösterilir.
    /// Geçersiz alan varsa null döner.
    /// </summary>
    private Hayvan? FormdanOku()
    {
        hataGosterici.ClearErrors();
        var hayvan = new Hayvan { Id = _hayvanId ?? 0 };

        Aktar(txtKupeNo, () => hayvan.KupeNo = txtKupeNo.Text);
        Aktar(lkpTur, () => hayvan.HayvanTuruId = lkpTur.EditValue as int?
            ?? throw new ArgumentException("Hayvan türü seçilmelidir."));
        Aktar(txtIrk, () => hayvan.Irk = txtIrk.Text);
        Aktar(dtDogumTarihi, () => hayvan.DogumTarihi = dtDogumTarihi.EditValue as DateTime?);
        Aktar(dtGirisTarihi, () => hayvan.GirisTarihi = dtGirisTarihi.EditValue as DateTime?
            ?? throw new ArgumentException("Giriş tarihi boş bırakılamaz."));
        Aktar(spnGirisKilosu, () => hayvan.GirisKilosu = spnGirisKilosu.Value);
        hayvan.Cinsiyet = (Cinsiyet)cmbCinsiyet.EditValue;
        hayvan.Durum = (HayvanDurumu)cmbDurum.EditValue;
        hayvan.GrupId = lkpGrup.EditValue as int?;
        hayvan.AnneId = lkpAnne.EditValue as int?;

        return hataGosterici.HasErrors ? null : hayvan;
    }

    private void Aktar(BaseEdit kutu, Action atama)
    {
        try
        {
            atama();
        }
        catch (ArgumentException ex)
        {
            hataGosterici.SetError(kutu, ex.Message);
        }
    }

    // ---- Olaylar ----

    private void BtnKaydet_Click(object sender, EventArgs e)
    {
        if (FormdanOku() is not Hayvan hayvan)
            return;

        try
        {
            if (_hayvanId is null)
                _servis.Ekle(hayvan);
            else
                _servis.Guncelle(hayvan);

            KaydedilenId = hayvan.Id;
            DialogResult = DialogResult.OK; // Formu kapatır.
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex); // Form açık kalır, kullanıcı düzeltip tekrar dener.
        }
    }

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
            lkpAnne.Properties.DataSource = _servis.AnneAdaylariniListele(turId, _hayvanId ?? 0);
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

    /// <summary>Grup ve anne kutularındaki çarpı (X) butonu seçimi temizler.</summary>
    private void Lookup_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Clear)
            ((LookUpEdit)sender).EditValue = null;
    }
}
