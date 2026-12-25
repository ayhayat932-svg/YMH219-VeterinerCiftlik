using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>Ana sayfadaki kartların açtığı ekranlar.</summary>
public enum AnaSayfaHedefi { Hayvanlar, SutKayitlari, Uyarilar, AsiHatirlatmalari }

/// <summary>
/// Program açılınca görünen özet: üstte kartlar, ortada süt ve tür grafikleri, altta okunmamış uyarılar.
/// Ekranları kendisi açmaz; neye tıklandığını olayla bildirir, ekranı ana form açar.
/// </summary>
public class AnaSayfaForm : XtraForm
{
    private readonly CiftlikOzetiServisi _servis = new();

    private readonly OzetKarti _krtHayvan = new("Çiftlikteki hayvan", "business objects/bo_contact");
    private readonly OzetKarti _krtSut = new("Bugünkü süt", "chart/charttype_splinearea");
    private readonly OzetKarti _krtUyari = new("Okunmamış uyarı", "icon builder/actions_bell");
    private readonly OzetKarti _krtAsi = new("Yaklaşan aşı", "scheduling/calendar");

    private readonly ChartControl _grafikSut = new() { Name = "chtSut" };
    private readonly ChartControl _grafikTur = new() { Name = "chtTur" };
    private readonly GridControl _grid = new() { Name = "gridUyarilar", Dock = DockStyle.Fill };
    private readonly GridView _tablo;
    private readonly LabelControl _lblUyariYok;

    public event EventHandler<AnaSayfaHedefi>? EkranIstendi;

    /// <summary>Bir uyarı satırına tıklandı.</summary>
    public event EventHandler<Uyari>? UyariSecildi;

    public AnaSayfaForm()
    {
        Text = "Ana Sayfa";
        Name = "AnaSayfaForm";

        _krtHayvan.Tiklandi += (_, _) => EkranIstendi?.Invoke(this, AnaSayfaHedefi.Hayvanlar);
        _krtSut.Tiklandi += (_, _) => EkranIstendi?.Invoke(this, AnaSayfaHedefi.SutKayitlari);
        _krtUyari.Tiklandi += (_, _) => EkranIstendi?.Invoke(this, AnaSayfaHedefi.Uyarilar);
        _krtAsi.Tiklandi += (_, _) => EkranIstendi?.Invoke(this, AnaSayfaHedefi.AsiHatirlatmalari);

        SutGrafiginiKur();
        TurGrafiginiKur();
        _tablo = UyariTablosunuKur();
        _lblUyariYok = new LabelControl { Text = "Okunmamış uyarı yok.", AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill, Visible = false };
        _lblUyariYok.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

        Controls.Add(YerlesimiKur());
    }

    // ---- Yerleşim ----

    /// <summary>4 eşit sütun; satırlar: kartlar (sabit yükseklik), grafikler, uyarılar (kalan alanı paylaşır).</summary>
    private TablePanel YerlesimiKur()
    {
        var panel = new TablePanel { Dock = DockStyle.Fill, Padding = new Padding(LogicalToDeviceUnits(6)) };
        for (int i = 0; i < 4; i++)
            panel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 25F));
        panel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, LogicalToDeviceUnits(106)));
        panel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 55F));
        panel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 45F));

        Ekle(panel, _krtHayvan, 0, 0);
        Ekle(panel, _krtSut, 0, 1);
        Ekle(panel, _krtUyari, 0, 2);
        Ekle(panel, _krtAsi, 0, 3);
        Ekle(panel, Bolum($"Son {CiftlikOzeti.SutGunSayisi} günün sütü (lt/gün)", _grafikSut), 1, 0, genislik: 3);
        Ekle(panel, Bolum("Türlere göre hayvan sayısı (kanatlı hariç)", _grafikTur), 1, 3);
        Ekle(panel, Bolum("Okunmamış uyarılar (tıklayınca ilgili kayıtlar açılır)", _grid, _lblUyariYok), 2, 0, genislik: 4);
        return panel;
    }

    private void Ekle(TablePanel panel, Control kontrol, int satir, int sutun, int genislik = 1)
    {
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(LogicalToDeviceUnits(5));
        panel.Controls.Add(kontrol);
        panel.SetCell(kontrol, satir, sutun);
        panel.SetColumnSpan(kontrol, genislik);
    }

    private static GroupControl Bolum(string baslik, params Control[] icerik)
    {
        var bolum = new GroupControl { Text = baslik };
        foreach (Control c in icerik)
        {
            c.Dock = DockStyle.Fill;
            bolum.Controls.Add(c);
        }
        return bolum;
    }

    private void SutGrafiginiKur()
    {
        var seri = new Series("Süt", ViewType.Line) { ArgumentScaleType = ScaleType.DateTime, CrosshairLabelPattern = "{A:dd.MM.yyyy}: {V:n1} lt" };
        var cizgi = (LineSeriesView)seri.View;
        cizgi.Color = Gorunum.GrafikRengi;
        cizgi.MarkerVisibility = DefaultBoolean.True;
        cizgi.LineMarkerOptions.Size = 7;
        _grafikSut.Series.Add(seri);
        GrafigiSadelestir(_grafikSut);

        var diyagram = (XYDiagram)_grafikSut.Diagram;
        diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        diyagram.AxisX.Label.TextPattern = "{A:dd.MM}";
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowRotate = false;
        diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = false; // Günler arasındaki fark görünsün.
    }

    private void TurGrafiginiKur()
    {
        var seri = new Series("Hayvan", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative, CrosshairLabelPattern = "{A}: {V:n0}" };
        var cubuk = (SideBySideBarSeriesView)seri.View;
        cubuk.Color = Gorunum.GrafikRengi;
        cubuk.FillStyle.FillMode = FillMode.Solid;
        cubuk.Border.Visibility = DefaultBoolean.False;
        cubuk.BarWidth = 0.5;
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V:n0}";
        seri.Label.LineVisibility = DefaultBoolean.False;
        seri.Label.LineLength = 2;
        seri.Label.Border.Visibility = DefaultBoolean.False;
        seri.Label.BackColor = Color.Transparent;
        ((SideBySideBarSeriesLabel)seri.Label).Position = BarSeriesLabelPosition.Top;
        _grafikTur.Series.Add(seri);
        GrafigiSadelestir(_grafikTur);

        var diyagram = (XYDiagram)_grafikTur.Diagram;
        diyagram.Rotated = true;               // Yatay çubuk: tür adları rahat okunur.
        diyagram.AxisX.Reverse = true;         // En kalabalık tür en üstte.
        diyagram.AxisY.Visibility = DefaultBoolean.False; // Sayı çubuğun ucunda yazıyor.
        diyagram.AxisY.GridLines.Visible = false;
    }

    /// <summary>Tek serili grafiklerde lejant gereksizdir: ne çizildiği bölüm başlığında yazar.</summary>
    private static void GrafigiSadelestir(ChartControl grafik)
    {
        grafik.Legend.Visibility = DefaultBoolean.False;
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.AutoLayout = false; // Küçük ekranda tarihleri kendiliğinden gizlemesin.
    }

    private GridView UyariTablosunuKur()
    {
        var tablo = new GridView(_grid);
        _grid.MainView = tablo;
        tablo.OptionsBehavior.Editable = false;
        tablo.OptionsBehavior.AutoPopulateColumns = false;
        tablo.OptionsView.ShowIndicator = false;
        tablo.OptionsSelection.EnableAppearanceFocusedRow = false; // Burada satır seçilmez, tıklanır.
        tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
        tablo.OptionsView.RowAutoHeight = true;
        Gorunum.TabloyuDuzenle(tablo);

        var onem = new RepositoryItemImageComboBox();
        onem.Items.AddEnum(typeof(OnemDerecesi));
        _grid.RepositoryItems.Add(onem);
        Sutun(tablo, "OnemDerecesi", "Önem", 70).ColumnEdit = onem;
        GridColumn tarih = Sutun(tablo, "Tarih", "Tarih", 100);
        tarih.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
        var cokSatirli = new RepositoryItemMemoEdit();
        _grid.RepositoryItems.Add(cokSatirli);
        Sutun(tablo, "Mesaj", "Uyarı", 900).ColumnEdit = cokSatirli;

        tablo.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == "OnemDerecesi" && tablo.GetRow(e.RowHandle) is Uyari uyari)
                Gorunum.Boya(e, Gorunum.OnemRengi(uyari.OnemDerecesi));
        };
        tablo.RowClick += (_, e) =>
        {
            // Olay bittikten sonra açılsın: tablo tıklamayı işlerken başka sekmeye geçilmesin.
            if (e.Button == MouseButtons.Left && tablo.GetRow(e.RowHandle) is Uyari uyari)
                BeginInvoke(() => UyariSecildi?.Invoke(this, uyari));
        };
        _grid.Cursor = Cursors.Hand;
        return tablo;
    }

    private static GridColumn Sutun(GridView tablo, string alan, string baslik, int genislik)
    {
        GridColumn sutun = tablo.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;
        return sutun;
    }

    // ---- Veri ----

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Yenile();
    }

    /// <summary>Ana form bu sekmeye dönülünce ve açılıştaki uyarı kontrolünden sonra çağırır.</summary>
    public void Yenile()
    {
        try
        {
            Goster(_servis.Getir());
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void Goster(CiftlikOzeti ozet)
    {
        _krtHayvan.Goster($"{ozet.ToplamHayvan:n0}", $"{ozet.TekHayvanSayisi:n0} tek kayıtlı, {ozet.KanatliSayisi:n0} kanatlı");

        string onceki = ozet.OncekiSut is GunlukSut o ? $"Önceki: {o.Litre:n1} lt ({o.Tarih:dd.MM.yyyy})" : "Son 30 günde kayıt yok";
        _krtSut.Goster(ozet.BugunkuSut is decimal bugun ? $"{bugun:n1} lt" : "Kayıt yok", onceki);

        int yuksek = ozet.Uyarilar.Count(u => u.OnemDerecesi >= OnemDerecesi.Yuksek);
        _krtUyari.Goster($"{ozet.Uyarilar.Count:n0}", yuksek > 0 ? $"{yuksek:n0} tanesi yüksek önemli" : "Yüksek önemli uyarı yok",
            yuksek > 0 ? Gorunum.Kotu : ozet.Uyarilar.Count > 0 ? Gorunum.Dikkat : null);

        _krtAsi.Goster($"{ozet.YaklasanAsi:n0}",
            ozet.GecikenAsi > 0 ? $"{ozet.GecikenAsi:n0} tanesinin tarihi geçti" : $"{AsiHatirlatmaServisi.KacGunOnce} gün içinde yapılacak",
            ozet.GecikenAsi > 0 ? Gorunum.Kotu : ozet.YaklasanAsi > 0 ? Gorunum.Dikkat : null);

        _grafikSut.Series[0].Points.Clear();
        foreach (GunlukSut gun in ozet.SonGunlerinSutu)
            _grafikSut.Series[0].Points.Add(new SeriesPoint(gun.Tarih, (double)gun.Litre));

        _grafikTur.Series[0].Points.Clear();
        foreach (TurSayisi tur in ozet.TurDagilimi)
            _grafikTur.Series[0].Points.Add(new SeriesPoint(tur.Tur, tur.Adet));

        _grid.DataSource = ozet.Uyarilar;
        _grid.Visible = ozet.Uyarilar.Count > 0;
        _lblUyariYok.Visible = ozet.Uyarilar.Count == 0;
    }
}
