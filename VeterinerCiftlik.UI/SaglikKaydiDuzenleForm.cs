using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Sağlık kaydı: tarih, grup, belirti, teşhis, tedavi ve not. Hayvan, sağlık ekranında (kategori → küpe no / kümes / ad)
/// önceden seçilmiştir; formun başlığında görünür. Grup bilgi amaçlıdır: hayvanın o tarihte bulunduğu grup
/// önerilir, kullanıcı aynı türün başka bir grubunu seçebilir ya da boş bırakabilir.
/// </summary>
public partial class SaglikKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly SaglikKaydiServisi _servis = new();

    /// <summary>Kaydın ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    /// <summary>Son önerilen grup; tarih değişince, kullanıcı grubu elle değiştirmediyse yeni öneri yazılır.</summary>
    private int? _onerilenGrupId;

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
        Hayvan? hayvan = HayvanSecimi.Getir(_hayvanId);
        string kimlik = HayvanSecimi.Kimlik(hayvan);

        // Sadece bu hayvanın türündeki gruplar seçilebilir.
        lkpGrup.Properties.DataSource = hayvan is null ? new List<Grup>() : new GrupServisi().TureGoreListele(hayvan.HayvanTuruId);

        if (kayit is null)
        {
            Text = "Yeni Sağlık Kaydı" + kimlik;
            dtTarih.EditValue = DateTime.Today; // Olay, o günkü grubu önerir.
            ActiveControl = memBelirti; // Tarih bugün gelir; doğrudan belirti yazılsın.
            return;
        }

        Text = "Sağlık Kaydı Düzenle" + kimlik;
        dtTarih.EditValue = kayit.Tarih;
        lkpGrup.EditValue = kayit.GrupId; // Kayıtlı grup korunur (öneri ile ezilmez).
        _onerilenGrupId = kayit.GrupId;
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
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Sağlık ekranında önce hayvan seçilmelidir."),
            GrupId = lkpGrup.EditValue as int?
        };
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(memBelirti, () => kayit.Belirti = memBelirti.Text);
        Aktar(memTeshis, () => kayit.Teshis = memTeshis.Text);
        Aktar(memTedavi, () => kayit.Tedavi = memTedavi.Text);
        Aktar(memNot, () => kayit.Not = memNot.Text);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((SaglikKaydi)kayit);

    // ---- Olaylar ----

    /// <summary>Tarih değişince hayvanın o gün bulunduğu grup önerilir (kullanıcı grubu elle değiştirmediyse).</summary>
    private void DtTarih_EditValueChanged(object sender, EventArgs e)
    {
        if (_hayvanId is not int hayvanId || dtTarih.EditValue is not DateTime tarih)
            return;
        if ((lkpGrup.EditValue as int?) != _onerilenGrupId)
            return; // Kullanıcının seçimine dokunma.

        _onerilenGrupId = _servis.TarihtekiGrupId(hayvanId, tarih);
        lkpGrup.EditValue = _onerilenGrupId;
    }
}
