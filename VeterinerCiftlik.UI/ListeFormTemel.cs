using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tüm liste ekranlarının ortak atası: butonlar, grid, yenileme ve silme akışı burada.
/// Alt sınıf sadece sütunlarını ve hangi servisi kullanacağını söyler.
/// Abstract olması daha doğru olurdu, ancak Visual Studio tasarımcısı soyut formu açamadığı için
/// alt sınıfların doldurması gereken metotlar virtual yazıldı.
/// </summary>
public partial class ListeFormTemel : XtraForm
{
    private bool _yuklendi;

    public ListeFormTemel()
    {
        InitializeComponent();
        // Sütunları alt sınıf kendisi ekler; grid veriden kendiliğinden sütun (Id, OlusturmaTarihi...) üretmesin.
        gridView.OptionsBehavior.AutoPopulateColumns = false;
        Gorunum.TabloyuDuzenle(gridView);
        gridView.RowCellStyle += GridView_RowCellStyle;

        Gorunum.OneCikar(btnYeni, "icon builder/actions_add");
        Gorunum.IkonVer(btnDuzenle, "icon builder/actions_edit");
        Gorunum.IkonVer(btnSil, "icon builder/actions_trash");
        Gorunum.IkonVer(btnYenile, "icon builder/actions_refresh");
    }

    // ---- Alt sınıfların dolduracağı metotlar ----

    protected virtual IReadOnlyList<BaseEntity> VerileriGetir() => throw new NotImplementedException();

    /// <param name="kayitId">Null ise yeni kayıt.</param>
    protected virtual DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => throw new NotImplementedException();

    protected virtual void KaydiSil(int id) => throw new NotImplementedException();

    /// <summary>
    /// Hücrenin yazı rengi; null ise normal. Alt sınıf anlam taşıyan değerleri renklendirir
    /// (ör. tartımda kilo kaybı kırmızı). Renkler <see cref="Gorunum"/>'den alınır.
    /// </summary>
    /// <param name="alan">Sütunun property adı.</param>
    protected virtual Color? HucreRengi(BaseEntity kayit, string alan) => null;

    /// <summary>Alt sınıfların gridi özelleştirebilmesi için.</summary>
    protected DevExpress.XtraGrid.Views.Grid.GridView Grid => gridView;

    /// <summary>
    /// Butonların sağına (birden çok çağrılırsa bir öncekinin sağına) bir kontrol ekler: "etiket: [kontrol]".
    /// Alt sınıf filtre değişince <see cref="Yenile"/> çağırır. Etiket, gizlenip gösterilebilsin diye döner.
    /// </summary>
    protected LabelControl UstPaneleEkle(string etiket, Control kontrol, int genislik = 220)
    {
        int x = (pnlUst.Controls.Count > 4 ? pnlUst.Controls[^1].Right : btnYenile.Right) + 30;
        var lbl = new LabelControl { Text = etiket, AutoSizeMode = LabelAutoSizeMode.Default };
        pnlUst.Controls.Add(lbl);
        lbl.Location = new Point(x, (pnlUst.Height - lbl.Height) / 2);

        kontrol.Width = genislik;
        pnlUst.Controls.Add(kontrol);
        // Etiket metni sonradan uzayabilir (ör. "Küpe No:" → "Kümes / Sürü:"); kontrol yine de etiketin yanında dursun.
        lbl.SizeChanged += (_, _) => kontrol.Left = lbl.Right + 8;
        kontrol.Location = new Point(lbl.Right + 8, (pnlUst.Height - kontrol.Height) / 2);
        return lbl;
    }

    /// <summary>"Yeni" butonu ne zaman açık olsun (ör. tartımda önce hayvan seçilmeli).</summary>
    protected virtual bool YeniEklenebilir => true;

    /// <summary>
    /// true ise ekran sağlık verisidir: çiftçi sadece görüntüler, Yeni / Düzenle / Sil kilit ekranını açar
    /// (veteriner şifresi). Aynı kural servis katmanında da denetlenir.
    /// </summary>
    protected virtual bool VeterinerKilitli => false;

    private LabelControl? _lblKilit;

    /// <summary>Üst panelde, son kontrolün sağında kilit durumunu gösterir: "Kilitli: sadece görüntüleme" / "Veteriner modu".</summary>
    private void KilitDurumunuGoster()
    {
        if (!VeterinerKilitli)
            return;
        if (_lblKilit is null)
        {
            _lblKilit = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Horizontal, Cursor = Cursors.Hand };
            _lblKilit.Appearance.FontStyleDelta = FontStyle.Bold;
            _lblKilit.Click += (_, _) => { if (!VeterinerYetkisi.VeterinerMi) KilidiAc(); };
            pnlUst.Controls.Add(_lblKilit);
            VeterinerYetkisi.Degisti += VeterinerYetkisi_Degisti;
            FormClosed += (_, _) => VeterinerYetkisi.Degisti -= VeterinerYetkisi_Degisti; // Statik olaya bağlı kalıp bellekte tutulmasın.
        }

        bool veteriner = VeterinerYetkisi.VeterinerMi;
        _lblKilit.Text = veteriner ? "Veteriner modu" : "Kilitli: sadece görüntüleme";
        _lblKilit.ToolTip = veteriner ? "Sağlık verilerinde değişiklik yapılabilir. Kilitlemek için Sağlık > Kilitle." : "Değişiklik için tıklayıp veteriner şifresini girin.";
        _lblKilit.Appearance.ForeColor = veteriner
            ? DevExpress.LookAndFeel.DXSkinColors.ForeColors.Information
            : DevExpress.LookAndFeel.DXSkinColors.ForeColors.Warning;
        int sag = pnlUst.Controls.Cast<Control>().Where(c => c != _lblKilit && c is not SearchControl).Max(c => c.Right);
        _lblKilit.Location = new Point(sag + 30, (pnlUst.Height - _lblKilit.Height) / 2);
    }

    private void VeterinerYetkisi_Degisti(object? sender, EventArgs e)
    {
        if (IsHandleCreated)
            BeginInvoke(KilitDurumunuGoster);
    }

    /// <summary>Kilitli ekranda değişiklikten önce çağrılır: veteriner değilse kilit ekranı açılır.</summary>
    private bool KilidiAc() => !VeterinerKilitli || VeterinerGirisForm.GirisIste(this);

    private LabelControl? _lblBilgi;

    /// <summary>
    /// Liste yerine ortada bir yönlendirme yazısı gösterir (ör. "Önce kategori seçin.").
    /// <paramref name="bilgi"/> null ise liste görünür.
    /// </summary>
    protected void ListeYerineBilgiGoster(string? bilgi)
    {
        if (_lblBilgi is null)
        {
            _lblBilgi = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Dock = DockStyle.Fill,
                Visible = false
            };
            _lblBilgi.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            _lblBilgi.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            _lblBilgi.Appearance.Font = new Font(Font.FontFamily, 11f);
            _lblBilgi.Appearance.ForeColor = Color.DimGray;
            Controls.Add(_lblBilgi);
            _lblBilgi.BringToFront(); // Üst panelden sonra yerleşsin, onu kapatmasın.
        }

        _lblBilgi.Text = bilgi;
        _lblBilgi.Visible = bilgi is not null;
        gridControl.Visible = bilgi is null;
    }

    /// <summary>Filtre gibi ekran içi değişikliklerden sonra listeyi yeniden yükler.</summary>
    protected void Yenile() => ListeyiYenile();

    // ---- Sütun yardımcıları ----

    /// <param name="alan">Property adı. Noktayla bağlı kayda geçilebilir: "HayvanTuru.Ad".</param>
    protected GridColumn SutunEkle(string alan, string baslik, string? bicim = null)
    {
        GridColumn sutun = gridView.Columns.AddVisible(alan, baslik);

        if (bicim is not null)
        {
            sutun.DisplayFormat.FormatType = FormatType.Custom;
            sutun.DisplayFormat.FormatString = bicim;
        }

        // İlk sütunun altında toplam kayıt sayısı görünür.
        if (gridView.Columns.Count == 1)
            sutun.Summary.Add(SummaryItemType.Count, alan, "{0} kayıt");

        return sutun;
    }

    protected void TarihSutunuEkle(string alan, string baslik)
    {
        GridColumn sutun = SutunEkle(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    /// <summary>Sütunda "Disi" yerine enum'daki [Display(Name = "Dişi")] adını gösterir.</summary>
    protected void EnumSutunuEkle<TEnum>(string alan, string baslik) where TEnum : struct, Enum
    {
        var editor = new RepositoryItemImageComboBox();
        editor.Items.AddEnum(typeof(TEnum));
        gridControl.RepositoryItems.Add(editor);
        SutunEkle(alan, baslik).ColumnEdit = editor;
    }

    // ---- Ortak akış ----

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) // Visual Studio tasarımcısında veritabanına bağlanma.
            return;

        ListeyiYenile();
        KilitDurumunuGoster();
        Gorunum.AramaEkle(pnlUst, gridControl, gridView);
        _yuklendi = true;
    }

    /// <summary>
    /// Kullanıcı bu sekmeye geri döndüğünde ana form çağırır.
    /// Örnek: gruplar sekmesinde adı değişen grup, hayvan listesinde de güncel görünsün.
    /// </summary>
    public void SekmeyeDonuldu()
    {
        if (_yuklendi)
            ListeyiYenile();
    }

    private BaseEntity? SeciliKayit => gridView.GetFocusedRow() as BaseEntity;

    private void ListeyiYenile(int? secilecekId = null)
    {
        try
        {
            int? id = secilecekId ?? SeciliKayit?.Id;
            IReadOnlyList<BaseEntity> kayitlar = VerileriGetir();
            gridControl.DataSource = kayitlar;

            // Yenilemeden sonra kullanıcı aynı satırda kalsın.
            int sira = kayitlar.ToList().FindIndex(k => k.Id == id);
            if (sira >= 0)
                gridView.FocusedRowHandle = gridView.GetRowHandle(sira);

            ButonlariGuncelle();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void ButonlariGuncelle()
    {
        bool seciliVar = SeciliKayit is not null;
        btnYeni.Enabled = YeniEklenebilir;
        btnDuzenle.Enabled = seciliVar;
        btnSil.Enabled = seciliVar;
    }

    private void DuzenlemeFormunuAc(int? kayitId)
    {
        if (!KilidiAc())
            return;

        using DuzenlemeFormTemel form = DuzenlemeFormuOlustur(kayitId);
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.KaydedilenId);
    }

    private void SeciliyiDuzenle()
    {
        if (SeciliKayit is BaseEntity kayit)
            DuzenlemeFormunuAc(kayit.Id);
    }

    // ---- Olaylar ----

    private void BtnYeni_Click(object sender, EventArgs e) => DuzenlemeFormunuAc(null);

    private void BtnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    private void BtnYenile_Click(object sender, EventArgs e) => ListeyiYenile();

    private void BtnSil_Click(object sender, EventArgs e)
    {
        if (SeciliKayit is not BaseEntity kayit || !KilidiAc())
            return;

        // {kayit}: entity'nin ToString() metodu çalışır (hayvanda küpe no / at adı / sürü adı, diğerlerinde ad).
        if (!Mesajlar.Onayla(this, $"{kayit} silinsin mi?\nBu işlem geri alınamaz."))
            return;

        try
        {
            KaydiSil(kayit.Id);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }

        ListeyiYenile();
    }

    private void GridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is BaseEntity kayit)
            Gorunum.Boya(e, HucreRengi(kayit, e.Column.FieldName));
    }

    private void GridView_DoubleClick(object sender, EventArgs e)
    {
        // Başlığa ya da boş alana çift tıklanınca form açılmasın, sadece satırda açılsın.
        var konum = gridView.CalcHitInfo(gridControl.PointToClient(MousePosition));
        if (konum.InDataRow)
            SeciliyiDuzenle();
    }

    private void GridView_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e) => ButonlariGuncelle();
}
