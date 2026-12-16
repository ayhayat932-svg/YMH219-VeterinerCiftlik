using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Süt kaydı: sadece tarih, sabah ve akşam sütü girilir. Hayvan, süt ekranında (kategori → küpe no)
/// önceden seçilmiştir; formun başlığında görünür.
/// </summary>
public partial class SutKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly SutKaydiServisi _servis = new();

    /// <summary>Kaydın ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    public SutKaydiDuzenleForm() : this(null) { }

    public SutKaydiDuzenleForm(int? kayitId, int? hayvanId = null) : base(kayitId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        SutKaydi? kayit = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanId = kayit?.HayvanId ?? _hayvanId;

        string? kupeNo = _hayvanId is int hayvanId
            ? HayvanSecimi.Listele(hayvanId).FirstOrDefault(h => h.Id == hayvanId)?.KupeNo
            : null;
        string kimlik = kupeNo is null ? "" : $" - Küpe No: {kupeNo}";

        if (kayit is null)
        {
            Text = "Yeni Süt Kaydı" + kimlik;
            dtTarih.EditValue = DateTime.Today;
            ActiveControl = spnSabahLt; // Tarih bugün gelir; doğrudan sabah sütü yazılsın.
            return;
        }

        Text = "Süt Kaydı Düzenle" + kimlik;
        dtTarih.EditValue = kayit.Tarih;
        spnSabahLt.Value = kayit.SabahLt;
        spnAksamLt.Value = kayit.AksamLt;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new SutKaydi
        {
            Id = KayitId ?? 0,
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Süt ekranında önce küpe no seçilmelidir.")
        };
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(spnSabahLt, () => kayit.SabahLt = spnSabahLt.Value);
        Aktar(spnAksamLt, () => kayit.AksamLt = spnAksamLt.Value);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((SutKaydi)kayit);
}
