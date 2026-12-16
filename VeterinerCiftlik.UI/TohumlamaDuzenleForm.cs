using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tohumlama kaydı: tarih, yöntem, boğa / sperma, tohumlayan ve gebelik kontrolü. Hayvan, tohumlama ekranında
/// (Büyükbaş → küpe no) önceden seçilmiştir; formun başlığında görünür.
/// Gebelik sonucu, kontrol tarihi girilmeden seçilemez.
/// </summary>
public partial class TohumlamaDuzenleForm : DuzenlemeFormTemel
{
    private readonly TohumlamaServisi _servis = new();

    /// <summary>Kaydın ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    public TohumlamaDuzenleForm() : this(null) { }

    public TohumlamaDuzenleForm(int? kayitId, int? hayvanId = null) : base(kayitId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;
        cmbYontem.Properties.Items.AddEnum(typeof(TohumlamaYontemi));
        cmbGebelikSonucu.Properties.Items.AddEnum(typeof(GebelikSonucu));
        dtTarih.Properties.MaxValue = DateTime.Today;
        dtGebelikKontrolTarihi.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        Tohumlama? kayit = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanId = kayit?.HayvanId ?? _hayvanId;
        string kimlik = HayvanSecimi.Kimlik(HayvanSecimi.Getir(_hayvanId));

        if (kayit is null)
        {
            Text = "Yeni Tohumlama" + kimlik;
            dtTarih.EditValue = DateTime.Today;
            cmbYontem.EditValue = TohumlamaYontemi.Suni;
            SonucuAyarla();
            return;
        }

        Text = "Tohumlama Düzenle" + kimlik;
        dtTarih.EditValue = kayit.Tarih;
        cmbYontem.EditValue = kayit.Yontem;
        txtBogaSperma.Text = kayit.BogaSperma;
        txtTohumlayan.Text = kayit.Tohumlayan;
        dtGebelikKontrolTarihi.EditValue = kayit.GebelikKontrolTarihi;
        cmbGebelikSonucu.EditValue = kayit.GebelikSonucu;
        SonucuAyarla();
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new Tohumlama
        {
            Id = KayitId ?? 0,
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Tohumlama ekranında önce küpe no seçilmelidir.")
        };
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tohumlama tarihi boş bırakılamaz."));
        Aktar(cmbYontem, () => kayit.Yontem = cmbYontem.EditValue as TohumlamaYontemi? ?? throw new ArgumentException("Yöntem seçilmelidir."));
        Aktar(txtBogaSperma, () => kayit.BogaSperma = txtBogaSperma.Text);
        Aktar(txtTohumlayan, () => kayit.Tohumlayan = txtTohumlayan.Text);
        Aktar(dtGebelikKontrolTarihi, () => kayit.GebelikKontrolTarihi = dtGebelikKontrolTarihi.EditValue as DateTime?);
        Aktar(cmbGebelikSonucu, () => kayit.GebelikSonucu = cmbGebelikSonucu.EditValue as GebelikSonucu?);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Tohumlama)kayit);

    /// <summary>Gebelik sonucu sadece kontrol yapıldıysa (tarihi girildiyse) seçilebilir.</summary>
    private void SonucuAyarla()
    {
        bool kontrolVar = dtGebelikKontrolTarihi.EditValue is DateTime;
        cmbGebelikSonucu.Enabled = kontrolVar;
        if (!kontrolVar)
            cmbGebelikSonucu.EditValue = null;
    }

    // ---- Olaylar ----

    private void DtGebelikKontrolTarihi_EditValueChanged(object sender, EventArgs e) => SonucuAyarla();
}
