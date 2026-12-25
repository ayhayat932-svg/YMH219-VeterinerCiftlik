using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Yapay zekanın aşı programına göre yazdığı hatırlatmalar: üstte liste, altta seçilen hatırlatmanın
/// çiftçiye ve veterinere giden metinleri. Okunmamışlar kalın; seçilince okundu sayılır.
/// Hatırlatmalar açılışta ve uygulama açık kaldıkça kendiliğinden üretilir (AnaForm); "Şimdi Kontrol Et" elle çalıştırır.
/// </summary>
public class AsiHatirlatmalariForm : XtraForm
{
    private readonly AsiHatirlatmaServisi _servis = new();
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view;
    private readonly MemoEdit _memCiftci = Metin(), _memVeteriner = Metin();
    private readonly LabelControl _lblBilgi = new() { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill };
    private readonly LabelControl _lblEposta = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Bottom };
    private readonly SimpleButton _btnKontrol = new() { Text = "Şimdi Kontrol Et", Width = 150, Dock = DockStyle.Left };
    private bool _mesgul;

    /// <summary>Hatırlatma okundu olunca ana form sayacı güncellesin diye.</summary>
    public event EventHandler? HatirlatmalarDegisti;

    public AsiHatirlatmalariForm()
    {
        Text = "Aşı Hatırlatmaları";
        Size = new Size(1100, 640);

        _view = new GridView(_grid);
        _grid.MainView = _view;
        _view.OptionsBehavior.Editable = false;
        Gorunum.TabloyuDuzenle(_view);
        _view.OptionsView.RowAutoHeight = true;
        _view.OptionsBehavior.AutoPopulateColumns = false;
        Sutun("Tarih", "Bildirim Zamanı", "dd.MM.yyyy HH:mm", 130);
        Sutun("EnYakinTarih", "Aşı Tarihi", "dd.MM.yyyy", 90);
        Sutun("Ozet", "Yaklaşan Aşılar", null, 420).ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
        Sutun("YazanMetni", "Yazan", null, 90).UnboundDataType = typeof(string);
        Sutun("EpostaDurumu", "E-posta", null, 260);
        _view.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == "YazanMetni" && e.IsGetData && e.Row is AsiHatirlatmasi h)
                e.Value = h.YapayZekaYazdi ? "Yapay zeka" : "Hazır metin";
        };
        _view.RowStyle += (_, e) =>
        {
            if (_view.GetRow(e.RowHandle) is AsiHatirlatmasi { OkunduMu: false })
                e.Appearance.FontStyleDelta = FontStyle.Bold;
        };
        _view.FocusedRowObjectChanged += (_, _) => SeciliyiGoster();

        // Üst şerit: buton + açıklama
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 48, Padding = new Padding(12, 8, 6, 8), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        Gorunum.OneCikar(_btnKontrol, "icon builder/actions_refresh");
        _btnKontrol.Click += async (_, _) => await KontrolEtAsync();
        ust.Controls.Add(_lblBilgi);
        ust.Controls.Add(new PanelControl { Dock = DockStyle.Left, Width = 10, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
        ust.Controls.Add(_btnKontrol);

        // Alt: çiftçi ve veteriner metinleri yan yana
        var metinler = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = 530 };
        metinler.Panel1.Controls.Add(Kutu("Çiftçiye", _memCiftci));
        metinler.Panel2.Controls.Add(Kutu("Veterinere", _memVeteriner));
        var alt = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        alt.Controls.Add(metinler);
        alt.Controls.Add(_lblEposta);

        var bolunmus = new SplitContainerControl { Dock = DockStyle.Fill, Horizontal = false, SplitterPosition = 250 };
        bolunmus.Panel1.Controls.Add(_grid);
        bolunmus.Panel2.Controls.Add(alt);

        Controls.Add(bolunmus);
        Controls.Add(ust);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _lblBilgi.Text =
            $"Aşı programına göre aşı tarihine {AsiHatirlatmaServisi.KacGunOnce} gün (ya da daha az) kalınca yapay zeka çiftçiye ve veterinere bildirim yazar. " +
            (_servis.EpostaAyarli ? "Bildirimler e-postayla da gönderilir." : "E-posta ayarlı değil: bildirimler sadece burada görünür (README > E-posta).");
        ListeyiYenile();
    }

    /// <summary>Ana form, yeni hatırlatma oluşunca ya da sekmeye dönülünce çağırır.</summary>
    public void ListeyiYenile(int? secilecekId = null)
    {
        try
        {
            List<AsiHatirlatmasi> liste = _servis.Listele();
            _grid.DataSource = liste;
            int sira = liste.FindIndex(h => h.Id == secilecekId);
            _view.FocusedRowHandle = _view.GetRowHandle(sira >= 0 ? sira : 0);
            SeciliyiGoster();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void SeciliyiGoster()
    {
        if (_view.GetFocusedRow() is not AsiHatirlatmasi h)
        {
            _memCiftci.Text = _memVeteriner.Text = "";
            _lblEposta.Text = _grid.DataSource is List<AsiHatirlatmasi> { Count: 0 }
                ? "Henüz hatırlatma yok. Önce Sağlık > Aşı Programı ekranından türlere aşı ve tekrar aralığı girin."
                : "";
            return;
        }

        _memCiftci.Text = h.CiftciMesaji.Replace("\n", Environment.NewLine);
        _memVeteriner.Text = h.VeterinerMesaji.Replace("\n", Environment.NewLine);
        _lblEposta.Text = "E-posta: " + (h.EpostaDurumu ?? "-");

        if (!h.OkunduMu)
        {
            try
            {
                _servis.OkunduIsaretle(h.Id);
                h.OkunduMu = true;
                _view.RefreshRow(_view.FocusedRowHandle);
                HatirlatmalarDegisti?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Mesajlar.Hata(this, ex);
            }
        }
    }

    private async Task KontrolEtAsync()
    {
        if (_mesgul)
            return;
        _mesgul = true;
        _btnKontrol.Enabled = false;
        UseWaitCursor = true;
        try
        {
            AsiHatirlatmasi? yeni = await _servis.KontrolEtAsync();
            ListeyiYenile(yeni?.Id);
            HatirlatmalarDegisti?.Invoke(this, EventArgs.Empty);
            if (yeni is null)
                XtraMessageBox.Show(this, $"Önümüzdeki {AsiHatirlatmaServisi.KacGunOnce} gün içinde hatırlatılmamış aşı yok.",
                    "Aşı Hatırlatmaları", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
        finally
        {
            UseWaitCursor = false;
            _btnKontrol.Enabled = true;
            _mesgul = false;
        }
    }

    private GridColumn Sutun(string alan, string baslik, string? tarihBicimi, int genislik)
    {
        GridColumn kolon = _view.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        if (tarihBicimi is not null)
        {
            kolon.DisplayFormat.FormatType = FormatType.DateTime;
            kolon.DisplayFormat.FormatString = tarihBicimi;
        }
        return kolon;
    }

    private static MemoEdit Metin()
    {
        var m = new MemoEdit { Dock = DockStyle.Fill };
        m.Properties.ReadOnly = true;
        m.Properties.ScrollBars = ScrollBars.Vertical;
        return m;
    }

    private static GroupControl Kutu(string baslik, Control icerik)
    {
        var kutu = new GroupControl { Text = baslik, Dock = DockStyle.Fill };
        kutu.Controls.Add(icerik);
        return kutu;
    }
}
