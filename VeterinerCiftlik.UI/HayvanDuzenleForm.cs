using DevExpress.XtraLayout.Utils;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Hayvan kaydı. Önce kategori seçilir, form ona göre şekil alır:
/// büyükbaş / küçükbaş tek tek küpe numarasıyla, at adıyla, kanatlılar sürü olarak (kümes / sürü adı + adet) kaydedilir.
/// </summary>
public partial class HayvanDuzenleForm : DuzenlemeFormTemel
{
    private readonly HayvanServisi _servis = new();

    /// <summary>Yeni kayıtta önceden seçili gelecek kategori (hayvan listesindeki filtre).</summary>
    private readonly HayvanKategorisi? _varsayilanKategori;

    private List<HayvanTuru> _turler = new();

    public HayvanDuzenleForm() : this(null) { }

    public HayvanDuzenleForm(int? kayitId, HayvanKategorisi? varsayilanKategori = null) : base(kayitId)
    {
        InitializeComponent();
        _varsayilanKategori = varsayilanKategori;

        // Enum değerlerini [Display] adlarıyla listeye ekler.
        cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        cmbCinsiyet.Properties.Items.AddEnum(typeof(Cinsiyet));
        cmbDurum.Properties.Items.AddEnum(typeof(HayvanDurumu));
        dtDogumTarihi.Properties.MaxValue = DateTime.Today;
        dtGirisTarihi.Properties.MaxValue = DateTime.Today;
        spnAdet.Properties.MinValue = 1;
        cmbKategori.Properties.NullText = "Seçiniz";
    }

    private HayvanKategorisi? SeciliKategori => cmbKategori.EditValue as HayvanKategorisi?;

    protected override void FormuHazirla()
    {
        _turler = new HayvanTuruServisi().Listele();
        lkpTur.Properties.DataSource = _turler;

        if (KayitId is not int id)
        {
            Text = "Yeni Hayvan";
            cmbCinsiyet.EditValue = Cinsiyet.Disi;
            cmbDurum.EditValue = HayvanDurumu.Aktif;
            dtGirisTarihi.EditValue = DateTime.Today;
            spnAdet.Value = 1;
            cmbKategori.EditValue = _varsayilanKategori; // Formu kategoriye göre düzenler.
            FormuKategoriyeGoreDuzenle();
            return;
        }

        Hayvan hayvan = _servis.Getir(id);
        Text = $"Hayvan Düzenle - {hayvan.KupeNo}";
        cmbKategori.EditValue = _turler.FirstOrDefault(t => t.Id == hayvan.HayvanTuruId)?.Kategori;
        lkpTur.EditValue = hayvan.HayvanTuruId; // Grup ve anne listelerini de doldurur (LkpTur_EditValueChanged).
        txtKupeNo.Text = hayvan.KupeNo;
        spnAdet.Value = hayvan.Adet;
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

        // Kategori ayrıca saklanmaz, seçilen türden gelir; burada sadece seçilmiş olması istenir.
        Aktar(cmbKategori, () => _ = SeciliKategori ?? throw new ArgumentException("Kategori seçilmelidir."));
        Aktar(lkpTur, () => hayvan.HayvanTuruId = SecilenId(lkpTur, "Hayvan türü"));
        Aktar(txtKupeNo, () => hayvan.KupeNo = txtKupeNo.Text);
        Aktar(spnAdet, () => hayvan.Adet = (int)spnAdet.Value);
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

    /// <summary>
    /// Kategoriye göre: tür listesi daralır, kimlik alanının adı değişir (Küpe No / Adı / Kümes / Sürü),
    /// adet sadece kanatlıda, anne sadece kanatlı dışında görünür.
    /// </summary>
    private void FormuKategoriyeGoreDuzenle()
    {
        HayvanKategorisi? kategori = SeciliKategori;
        bool suru = kategori?.SuruOlarakTutulurMu() == true;

        List<HayvanTuru> turler = kategori is HayvanKategorisi k ? _turler.Where(t => t.Kategori == k).ToList() : _turler;
        lkpTur.Properties.DataSource = turler;
        if (lkpTur.EditValue is int turId && !turler.Any(t => t.Id == turId))
            lkpTur.EditValue = null;

        itemKupeNo.Text = (kategori?.KimlikEtiketi() ?? "Küpe No / Ad") + " *";
        itemGirisKilosu.Text = suru ? "Ort. Giriş Kilosu (kg / hayvan) *" : "Giriş Kilosu (kg) *";

        itemAdet.Visibility = suru ? LayoutVisibility.Always : LayoutVisibility.Never;
        itemAnne.Visibility = suru ? LayoutVisibility.Never : LayoutVisibility.Always;

        if (suru)
        {
            lkpAnne.EditValue = null; // Sürünün annesi olmaz.
            if (KayitId is null && cmbCinsiyet.EditValue is Cinsiyet.Disi)
                cmbCinsiyet.EditValue = Cinsiyet.Karisik;
        }
        else
        {
            spnAdet.Value = 1; // Tek hayvan.
            if (cmbCinsiyet.EditValue is Cinsiyet.Karisik)
                cmbCinsiyet.EditValue = Cinsiyet.Disi;
        }
    }

    // ---- Olaylar ----

    private void CmbKategori_EditValueChanged(object sender, EventArgs e) => FormuKategoriyeGoreDuzenle();

    /// <summary>Grup ve anne seçenekleri türe bağlıdır; tür değişince listeler yenilenir.</summary>
    private void LkpTur_EditValueChanged(object sender, EventArgs e)
    {
        lkpGrup.EditValue = null;
        lkpAnne.EditValue = null;

        if (lkpTur.EditValue is not int turId)
            return;

        // Kategori seçilmeden tür seçildiyse kategori türden gelir.
        HayvanKategorisi? turunKategorisi = _turler.FirstOrDefault(t => t.Id == turId)?.Kategori;
        if (turunKategorisi is not null && !Equals(cmbKategori.EditValue, turunKategorisi))
            cmbKategori.EditValue = turunKategorisi;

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
