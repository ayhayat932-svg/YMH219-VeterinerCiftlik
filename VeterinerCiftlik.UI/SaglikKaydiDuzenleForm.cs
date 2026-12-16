using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Sağlık kaydı: tarih, belirti, teşhis, tedavi ve not. Hayvan, sağlık ekranında (kategori → küpe no / kümes / ad)
/// önceden seçilmiştir; formun başlığında görünür.
/// </summary>
public partial class SaglikKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly SaglikKaydiServisi _servis = new();

    /// <summary>Kaydın ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    public SaglikKaydiDuzenleForm() : this(null) { }

    public SaglikKaydiDuzenleForm(int? kayitId, int? hayvanId = null) : base(kayitId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        SaglikKaydi? kayit = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanId = kayit?.HayvanId ?? _hayvanId;
        string kimlik = HayvanSecimi.Kimlik(HayvanSecimi.Getir(_hayvanId));

        if (kayit is null)
        {
            Text = "Yeni Sağlık Kaydı" + kimlik;
            dtTarih.EditValue = DateTime.Today;
            ActiveControl = memBelirti; // Tarih bugün gelir; doğrudan belirti yazılsın.
            return;
        }

        Text = "Sağlık Kaydı Düzenle" + kimlik;
        dtTarih.EditValue = kayit.Tarih;
        memBelirti.Text = kayit.Belirti;
        memTeshis.Text = kayit.Teshis;
        memTedavi.Text = kayit.Tedavi;
        memNot.Text = kayit.Not;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new SaglikKaydi
        {
            Id = KayitId ?? 0,
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Sağlık ekranında önce hayvan seçilmelidir.")
        };
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(memBelirti, () => kayit.Belirti = memBelirti.Text);
        Aktar(memTeshis, () => kayit.Teshis = memTeshis.Text);
        Aktar(memTedavi, () => kayit.Tedavi = memTedavi.Text);
        Aktar(memNot, () => kayit.Not = memNot.Text);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((SaglikKaydi)kayit);
}
