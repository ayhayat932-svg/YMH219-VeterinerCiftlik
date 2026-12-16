using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Laktasyon kaydı: kaçıncı laktasyon, başlangıç, bitiş ve kuru dönem. Hayvan, laktasyon ekranında
/// (kategori → küpe no) önceden seçilmiştir; formun başlığında görünür.
/// Kuru dönem, laktasyon bittikten sonra başladığı için bitiş girilmeden açılmaz.
/// </summary>
public partial class LaktasyonDuzenleForm : DuzenlemeFormTemel
{
    private readonly LaktasyonServisi _servis = new();

    /// <summary>Laktasyonun ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    public LaktasyonDuzenleForm() : this(null) { }

    public LaktasyonDuzenleForm(int? kayitId, int? hayvanId = null) : base(kayitId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;
        spnNo.Properties.MinValue = 1;
        dtBaslangic.Properties.MaxValue = DateTime.Today;
        dtBitis.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        Laktasyon? kayit = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanId = kayit?.HayvanId ?? _hayvanId;

        string? kupeNo = _hayvanId is int hayvanId
            ? HayvanSecimi.Listele(hayvanId).FirstOrDefault(h => h.Id == hayvanId)?.KupeNo
            : null;
        string kimlik = kupeNo is null ? "" : $" - Küpe No: {kupeNo}";

        if (kayit is null)
        {
            Text = "Yeni Laktasyon" + kimlik;
            spnNo.Value = _hayvanId is int h ? _servis.SiradakiNo(h) : 1; // Son laktasyonun bir fazlası önerilir.
            dtBaslangic.EditValue = DateTime.Today;
            KuruDonemiAyarla();
            ActiveControl = dtBaslangic;
            return;
        }

        Text = $"Laktasyon Düzenle{kimlik} ({kayit.No}. laktasyon)";
        spnNo.Value = kayit.No;
        dtBaslangic.EditValue = kayit.Baslangic;
        dtBitis.EditValue = kayit.Bitis;
        spnKuruDonemGun.Value = kayit.KuruDonemGun ?? 0;
        KuruDonemiAyarla();
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new Laktasyon
        {
            Id = KayitId ?? 0,
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Laktasyon ekranında önce küpe no seçilmelidir.")
        };
        Aktar(spnNo, () => kayit.No = (int)spnNo.Value);
        Aktar(dtBaslangic, () => kayit.Baslangic = dtBaslangic.EditValue as DateTime?
            ?? throw new ArgumentException("Laktasyon başlangıcı boş bırakılamaz."));
        Aktar(dtBitis, () => kayit.Bitis = dtBitis.EditValue as DateTime?);
        // 0 = henüz girilmedi (kuru dönem sonraki doğumla belli olur).
        Aktar(spnKuruDonemGun, () => kayit.KuruDonemGun = kayit.Bitis is null || spnKuruDonemGun.Value == 0
            ? null
            : (int)spnKuruDonemGun.Value);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Laktasyon)kayit);

    /// <summary>Kuru dönem sadece laktasyon bittiyse girilebilir.</summary>
    private void KuruDonemiAyarla()
    {
        bool bitti = dtBitis.EditValue is DateTime;
        spnKuruDonemGun.Enabled = bitti;
        if (!bitti)
            spnKuruDonemGun.Value = 0;
    }

    // ---- Olaylar ----

    private void DtBitis_EditValueChanged(object sender, EventArgs e) => KuruDonemiAyarla();
}
