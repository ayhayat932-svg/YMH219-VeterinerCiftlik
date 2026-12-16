using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Aşı kaydı: aşı adı, tarih ve sonraki doz. Hayvan, aşı ekranında (kategori → küpe no / kümes / ad)
/// önceden seçilmiştir; formun başlığında görünür. Kümeste aşı adı yerine "Verilen İlaç" sorulur.
/// </summary>
public partial class AsiKaydiDuzenleForm : DuzenlemeFormTemel
{
    private readonly AsiKaydiServisi _servis = new();

    /// <summary>Kaydın ait olduğu hayvan; yeni kayıtta listeden gelir, düzenlemede kayıttan okunur.</summary>
    private int? _hayvanId;

    /// <summary>"Aşı" ya da kümeste "Verilen İlaç"; etiket ve hata mesajında kullanılır.</summary>
    private string _asiEtiketi = "Aşı";

    public AsiKaydiDuzenleForm() : this(null) { }

    public AsiKaydiDuzenleForm(int? kayitId, int? hayvanId = null) : base(kayitId)
    {
        InitializeComponent();
        _hayvanId = hayvanId;
        dtTarih.Properties.MaxValue = DateTime.Today;
    }

    protected override void FormuHazirla()
    {
        AsiKaydi? kayit = KayitId is int id ? _servis.Getir(id) : null;
        _hayvanId = kayit?.HayvanId ?? _hayvanId;
        Hayvan? hayvan = HayvanSecimi.Getir(_hayvanId);
        HayvanKategorisi? kategori = hayvan?.HayvanTuru.Kategori;
        bool kumes = kategori == HayvanKategorisi.Kanatli;

        _asiEtiketi = kategori?.AsiEtiketi() ?? "Aşı";
        itemAsiAdi.Text = (kumes ? _asiEtiketi : "Aşı Adı") + " *";
        itemTarih.Text = (kumes ? "Veriliş Tarihi" : "Aşı Tarihi") + " *";

        // Daha önce bu kategoride girilen aşı / ilaç adları listede durur ve yazarken tamamlanır; yeni ad da yazılabilir.
        // Böylece aynı aşı farklı yazılıp doz takibi bozulmaz.
        cmbAsiAdi.Properties.Items.AddRange(_servis.AsiAdlari(kategori));

        string ne = kumes ? "İlaç" : "Aşı";
        string kimlik = HayvanSecimi.Kimlik(hayvan);
        if (kayit is null)
        {
            Text = $"Yeni {ne} Kaydı{kimlik}";
            dtTarih.EditValue = DateTime.Today;
            ActiveControl = cmbAsiAdi;
            return;
        }

        Text = $"{ne} Kaydı Düzenle{kimlik}";
        cmbAsiAdi.Text = kayit.AsiAdi;
        dtTarih.EditValue = kayit.Tarih;
        dtSonrakiAsiTarihi.EditValue = kayit.SonrakiAsiTarihi;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new AsiKaydi
        {
            Id = KayitId ?? 0,
            HayvanId = _hayvanId ?? throw new InvalidOperationException("Aşı ekranında önce hayvan seçilmelidir.")
        };
        Aktar(cmbAsiAdi, () => kayit.AsiAdi = string.IsNullOrWhiteSpace(cmbAsiAdi.Text)
            ? throw new ArgumentException($"{_asiEtiketi} boş bırakılamaz.")
            : cmbAsiAdi.Text);
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(dtSonrakiAsiTarihi, () => kayit.SonrakiAsiTarihi = dtSonrakiAsiTarihi.EditValue as DateTime?);
        return kayit;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((AsiKaydi)kayit);
}
