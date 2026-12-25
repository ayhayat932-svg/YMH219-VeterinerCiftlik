using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Bir hayvana ait kayıtların (tartım, süt) ortak liste ekranı. Adım adım çalışır:
/// 1) Kategori seçilir, 2) yanında çıkan kutudan hayvan seçilir (büyükbaş / küçükbaşta küpe no,
/// kanatlıda kümes / sürü, atta adı), 3) altta o hayvanın kayıtları listelenir.
/// "Yeni" seçili hayvana kayıt ekler; düzenleme formunda hayvan sorulmaz.
/// Alt sınıf sadece hangi kayıtları listeleyeceğini ve hangi formu açacağını söyler.
/// </summary>
public class HayvanSecimliListeFormTemel : ListeFormTemel
{
    private readonly ImageComboBoxEdit _cmbKategori = new();
    private readonly LookUpEdit _lkpHayvan = new();
    private readonly LabelControl _lblHayvan;
    private readonly bool _sadeceDisiler;

    /// <summary>Visual Studio tasarımcısı için; tüm kategoriler, tüm hayvanlar.</summary>
    public HayvanSecimliListeFormTemel() : this(null) { }

    /// <param name="kategoriler">Seçilebilecek kategoriler; null ise hepsi (süt: sadece büyükbaş ve küçükbaş).</param>
    /// <param name="sadeceDisiler">Hayvan kutusunda sadece dişiler (süt kaydı için).</param>
    public HayvanSecimliListeFormTemel(HayvanKategorisi[]? kategoriler, bool sadeceDisiler = false)
    {
        _sadeceDisiler = sadeceDisiler;

        // 1) Kategori
        _cmbKategori.Name = "cmbKategori";
        _cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        if (kategoriler is not null)
        {
            foreach (ImageComboBoxItem oge in _cmbKategori.Properties.Items.Cast<ImageComboBoxItem>().ToList())
                if (!kategoriler.Contains((HayvanKategorisi)oge.Value))
                    _cmbKategori.Properties.Items.Remove(oge);
        }
        _cmbKategori.Properties.NullText = "Seçiniz";
        _cmbKategori.EditValueChanged += (_, _) => KategoriDegisti();
        UstPaneleEkle("Kategori:", _cmbKategori, 180);

        // 2) Hayvan: küpe no / kümes / ad (kategori seçilince görünür)
        _lkpHayvan.Name = "lkpHayvan";
        _lkpHayvan.Properties.ValueMember = "Id";
        _lkpHayvan.Properties.DisplayMember = "KupeNo";
        _lkpHayvan.Properties.NullText = "Seçiniz";
        _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("KupeNo", "Küpe No"));
        _lkpHayvan.Properties.Columns.Add(new LookUpColumnInfo("Irk", "Irk"));
        _lkpHayvan.Properties.SearchMode = SearchMode.AutoFilter; // Küpe no yazarak da bulunur.
        _lkpHayvan.EditValueChanged += (_, _) => Yenile();
        _lblHayvan = UstPaneleEkle("Küpe No:", _lkpHayvan, 200);
        _lblHayvan.Visible = _lkpHayvan.Visible = false;
    }

    protected HayvanKategorisi? SeciliKategori => _cmbKategori.EditValue as HayvanKategorisi?;

    protected int? SeciliHayvanId => _lkpHayvan.EditValue as int?;

    protected Hayvan? SeciliHayvan => _lkpHayvan.GetSelectedDataRow() as Hayvan;

    protected override bool YeniEklenebilir => SeciliHayvanId is not null;

    /// <summary>Kategoriyi ve hayvanı seçer; başka ekrandan (ör. ana sayfadaki uyarıdan) doğrudan bu hayvana gelmek için.</summary>
    public void HayvaniGoster(Hayvan hayvan)
    {
        _cmbKategori.EditValue = hayvan.HayvanTuru.Kategori;
        _lkpHayvan.EditValue = hayvan.Id;
    }

    // ---- Alt sınıfların dolduracağı metotlar ----

    /// <summary>Yönlendirme yazısında geçer: "... {KayitlarAdi} görmek için ...".</summary>
    protected virtual string KayitlarAdi => "Kayıtları";

    protected virtual IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => throw new NotImplementedException();

    /// <param name="kayitId">Null ise yeni kayıt.</param>
    /// <param name="hayvanId">Üstte seçili hayvan; yeni kayıt ona eklenir.</param>
    protected virtual DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) => throw new NotImplementedException();

    /// <summary>Kategori değişince sütun başlıkları gibi ekrana özgü ayarlar (ör. kanatlıda "Ort. Ağırlık").</summary>
    protected virtual void KategoriyeGoreDuzenle(HayvanKategorisi? kategori) { }

    /// <summary>Grafik eklenmişse: listelenen kayıtlardan çizilecek noktalar (tarih → değer).</summary>
    protected virtual IEnumerable<(DateTime Tarih, double Deger)> GrafikNoktalari(IReadOnlyList<BaseEntity> kayitlar) => [];

    // ---- Grafik (süt eğrisi, kilo artışı) ----

    private ChartControl? _grafik;
    private SplitterControl? _ayirici;
    private string _grafikBasligi = "";
    private double _grafikOrani = 0.45; // Grafiğin ekran genişliğindeki payı; ayırıcı sürüklenince değişir.

    /// <summary>
    /// Listenin sağına, seçili hayvanın kayıtlarını zamana göre çizen bir çizgi grafiği ekler (DevExpress ChartControl).
    /// Sağda durur: bu tablolar az sütunludur, küçük ekranda da satırlara yer kalır.
    /// Aradaki ayırıcı sürüklenerek grafik genişletilip daraltılabilir.
    /// </summary>
    protected void GrafikEkle(string baslik, string birim)
    {
        _grafikBasligi = baslik;

        var seri = new Series(baslik, ViewType.Line) { ArgumentScaleType = ScaleType.DateTime };
        var gorunum = (LineSeriesView)seri.View;
        gorunum.Color = Gorunum.GrafikRengi;
        gorunum.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
        gorunum.LineMarkerOptions.Size = 6;
        seri.CrosshairLabelPattern = "{A:dd.MM.yyyy}: {V:n2} " + birim; // Fareyle üzerine gelince değer görünür.

        _grafik = new ChartControl { Name = "chtGrafik", Dock = DockStyle.Right, Visible = false };
        _grafik.Series.Add(seri);
        _grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        _grafik.Titles.Add(new ChartTitle { Text = baslik, Font = new Font("Segoe UI", 11F, FontStyle.Bold) });
        var diyagram = (XYDiagram)_grafik.Diagram;
        diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        diyagram.AxisX.Label.TextPattern = "{A:dd.MM}";
        diyagram.AxisY.Title.Text = birim;
        diyagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
        diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = false; // Küçük değişimler de görünsün.

        _ayirici = new SplitterControl { Dock = DockStyle.Right, Visible = false };
        _ayirici.SplitterMoved += (_, _) => _grafikOrani = Math.Clamp((double)_grafik.Width / ClientSize.Width, 0.2, 0.8);
        Resize += (_, _) => GrafikGenisliginiAyarla();

        // Yerleşim sırası (son eklenen önce yerleşir): üst panel, en sağa grafik, onun soluna ayırıcı; liste kalan alanı doldurur.
        Control ustPanel = Controls["pnlUst"]!;
        Controls.Add(_ayirici);
        Controls.Add(_grafik);
        ustPanel.SendToBack();
        Grid.GridControl.BringToFront();
        GrafikGenisliginiAyarla();
    }

    private void GrafikGenisliginiAyarla()
    {
        if (_grafik is not null && ClientSize.Width > 0)
            _grafik.Width = (int)(ClientSize.Width * _grafikOrani);
    }

    private void GrafigiDoldur(IReadOnlyList<BaseEntity> kayitlar)
    {
        if (_grafik is null || _ayirici is null)
            return;

        var noktalar = GrafikNoktalari(kayitlar).OrderBy(n => n.Tarih).ToList();
        Series seri = _grafik.Series[0];
        seri.Points.Clear();
        foreach (var (tarih, deger) in noktalar)
            seri.Points.Add(new SeriesPoint(tarih, deger));

        _grafik.Titles[0].Text = $"{_lkpHayvan.Text}: {_grafikBasligi}";
        _grafik.Visible = _ayirici.Visible = noktalar.Count > 1; // Tek noktadan çizgi olmaz.
    }

    // ---- Ortak akış ----

    /// <summary>Hayvan kutusu kategoriye göre adlanır ve sadece o kategorideki hayvanları listeler.</summary>
    private void KategoriDegisti()
    {
        HayvanKategorisi? k = SeciliKategori;
        string kimlik = k?.KimlikEtiketi() ?? "Küpe No";

        _lblHayvan.Text = kimlik + ":";
        _lkpHayvan.Properties.Columns["KupeNo"].Caption = kimlik;
        _lblHayvan.Visible = _lkpHayvan.Visible = k is not null;
        KategoriyeGoreDuzenle(k);

        if (DesignMode)
            return;

        HayvanListesiniDoldur();
        if (SeciliHayvanId is null)
            Yenile(); // Hayvan zaten boşsa EditValueChanged çalışmaz; yönlendirme yazısı yine güncellensin.
        else
            _lkpHayvan.EditValue = null; // Başka kategorinin hayvanı kalmasın (Yenile'yi bu tetikler).
    }

    private void HayvanListesiniDoldur()
    {
        if (SeciliKategori is not HayvanKategorisi k)
        {
            _lkpHayvan.Properties.DataSource = null;
            return;
        }

        _lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(SeciliHayvanId, _sadeceDisiler)
            .Where(h => h.HayvanTuru.Kategori == k)
            .OrderBy(h => h.KupeNo)
            .ToList();
    }

    protected sealed override IReadOnlyList<BaseEntity> VerileriGetir()
    {
        if (SeciliHayvanId is not int hayvanId)
        {
            ListeYerineBilgiGoster(SeciliKategori is HayvanKategorisi k
                ? $"{KayitlarAdi} görmek için yukarıdan {k.KimlikEtiketi().ToLower()} seçin."
                : "Önce yukarıdan hayvan kategorisini seçin.");
            GrafigiDoldur(Array.Empty<BaseEntity>());
            return Array.Empty<BaseEntity>();
        }

        ListeYerineBilgiGoster(null);
        IReadOnlyList<BaseEntity> kayitlar = HayvaninKayitlari(hayvanId);
        GrafigiDoldur(kayitlar);
        return kayitlar;
    }

    protected sealed override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        HayvanFormuOlustur(kayitId, SeciliHayvanId);
}
