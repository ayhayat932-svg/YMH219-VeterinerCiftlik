using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tartım kaydı: sadece tarih ve ağırlık girilir. Hayvan, tartım ekranında (kategori → küpe no / kümes / ad)
/// önceden seçilmiştir; formun başlığında görünür.
/// </summary>
public partial class TartimDuzenleForm : DuzenlemeFormTemel
{
    private readonly TartimServisi _servis = new();

    /// <summary>Tartımın ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    public TartimDuzenleForm() : this(null) { }

    public TartimDuzenleForm(int? kayitId, int? hayvanId = null) : base(kayitId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        Tartim? tartim = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanId = tartim?.HayvanId ?? _hayvanId;

        Hayvan? hayvan = _hayvanId is int hayvanId
            ? HayvanSecimi.Listele(hayvanId).FirstOrDefault(h => h.Id == hayvanId)
            : null;
        HayvanKategorisi? kategori = hayvan?.HayvanTuru.Kategori;
        string kimlik = hayvan is null ? "" : $" - {kategori?.KimlikEtiketi()}: {hayvan.KupeNo}";

        // Kanatlı sürüde tek tek tartılmaz, hayvan başı ortalama girilir.
        itemKilo.Text = kategori?.SuruOlarakTutulurMu() == true
            ? "Ortalama Ağırlık (kg / hayvan) *"
            : "Canlı Ağırlık (kg) *";

        if (tartim is null)
        {
            Text = "Yeni Tartım" + kimlik;
            dtTarih.EditValue = DateTime.Today;
            ActiveControl = spnKilo; // Tarih bugün gelir; doğrudan ağırlık yazılsın.
            return;
        }

        Text = "Tartım Düzenle" + kimlik;
        dtTarih.EditValue = tartim.Tarih;
        spnKilo.Value = tartim.Kilo;
    }

    protected override BaseEntity FormdanOku()
    {
        var tartim = new Tartim
        {
            Id = KayitId ?? 0,
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Tartım ekranında önce hayvan seçilmelidir.")
        };
        Aktar(dtTarih, () => tartim.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(spnKilo, () => tartim.Kilo = spnKilo.Value);
        return tartim;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Tartim)kayit);
}
