using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Yapay zekanın yazdığı raporlar: solda liste, sağda seçilen raporun metni.
/// Haftalık genel rapor açılışta kendiliğinden de üretilir (AnaForm).
/// </summary>
public partial class AIRaporlariForm : XtraForm
{
    private readonly AIRaporServisi _servis = new();
    private bool _mesgul;

    public AIRaporlariForm()
    {
        InitializeComponent();
        Gorunum.OneCikar(btnGenel, "icon builder/actions_add");
        Gorunum.IkonVer(btnHayvan, "icon builder/actions_add");
        Gorunum.IkonVer(btnSil, "icon builder/actions_trash");
        Gorunum.IkonVer(btnKopyala, "xaf/action_copy");

        GridColumn tarih = gridView.Columns.AddVisible("Tarih", "Tarih");
        tarih.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        var turEditoru = new RepositoryItemImageComboBox();
        turEditoru.Items.AddEnum(typeof(RaporTuru));
        gridControl.RepositoryItems.Add(turEditoru);
        gridView.Columns.AddVisible("Tur", "Tür").ColumnEdit = turEditoru;
        gridView.Columns.AddVisible("Hayvan.KupeNo", "Hayvan");
        gridView.FocusedRowObjectChanged += (_, _) => SeciliRaporuGoster();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        try
        {
            lkpHayvan.Properties.DataSource = HayvanSecimi.Listele(null);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }

        lblBilgi.Text = _servis.YapayZekaHazir
            ? $"Yapay zeka: {_servis.SaglayiciAdi}. Haftalık genel rapor, son rapordan {AIRaporServisi.RaporAraligiGun} gün geçince açılışta kendiliğinden üretilir."
            : "Yapay zeka kapalı: API anahtarı tanımlı değil (README > Yapay zeka kurulumu). Eski raporlar görüntülenebilir.";
        ListeyiYenile();
        DurumuGuncelle();
    }

    /// <summary>Ana form, açılışta yeni rapor üretildiğinde ya da sekmeye dönüldüğünde çağırır.</summary>
    public void ListeyiYenile(int? secilecekId = null)
    {
        try
        {
            List<AIRapor> raporlar = _servis.Listele();
            gridControl.DataSource = raporlar;
            int sira = raporlar.FindIndex(r => r.Id == secilecekId);
            gridView.FocusedRowHandle = gridView.GetRowHandle(sira >= 0 ? sira : 0);
            SeciliRaporuGoster();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private AIRapor? SeciliRapor => gridView.GetFocusedRow() as AIRapor;

    private void SeciliRaporuGoster()
    {
        memIcerik.Text = SeciliRapor is AIRapor r
            ? $"{(r.Tur == RaporTuru.Genel ? "HAFTALIK GENEL RAPOR" : $"HAYVAN RAPORU - {r.Hayvan?.KupeNo}")}  ({r.Tarih:dd.MM.yyyy HH:mm})\r\n\r\n" +
              r.Icerik.Replace("\r\n", "\n").Replace("\n", "\r\n")
            : "Henüz rapor yok. Yukarıdaki butonlarla oluşturabilirsiniz.";
        DurumuGuncelle();
    }

    private void DurumuGuncelle()
    {
        bool hazir = _servis.YapayZekaHazir && !_mesgul;
        btnGenel.Enabled = hazir;
        btnHayvan.Enabled = hazir && lkpHayvan.EditValue is int;
        btnSil.Enabled = !_mesgul && SeciliRapor is not null;
        btnKopyala.Enabled = SeciliRapor is not null;
    }

    /// <summary>Rapor üretimi ortak akışı: butonları kilitle, yapay zekayı bekle (ekran donmaz), sonucu seç.</summary>
    private async Task RaporUret(Func<Task<AIRapor>> uret, string bekleyenMetin)
    {
        _mesgul = true;
        DurumuGuncelle();
        memIcerik.Text = bekleyenMetin;
        try
        {
            AIRapor rapor = await uret();
            if (!IsDisposed)
                ListeyiYenile(rapor.Id);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                SeciliRaporuGoster();
                Mesajlar.Hata(this, ex);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                _mesgul = false;
                DurumuGuncelle();
            }
        }
    }

    // ---- Olaylar ----

    private async void BtnGenel_Click(object sender, EventArgs e) =>
        await RaporUret(() => _servis.GenelRaporOlusturAsync(), "Yapay zeka haftalık raporu hazırlıyor...");

    private async void BtnHayvan_Click(object sender, EventArgs e)
    {
        if (lkpHayvan.EditValue is int hayvanId)
            await RaporUret(() => _servis.HayvanRaporuOlusturAsync(hayvanId), $"Yapay zeka {lkpHayvan.Text} için rapor hazırlıyor...");
    }

    private void BtnSil_Click(object sender, EventArgs e)
    {
        if (SeciliRapor is not AIRapor rapor || !Mesajlar.Onayla(this, $"{rapor.Tarih:dd.MM.yyyy HH:mm} tarihli rapor silinsin mi?"))
            return;

        try
        {
            _servis.Sil(rapor.Id);
            ListeyiYenile();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void BtnKopyala_Click(object sender, EventArgs e)
    {
        if (SeciliRapor is not null)
            Clipboard.SetText(memIcerik.Text);
    }

    private void LkpHayvan_EditValueChanged(object sender, EventArgs e) => DurumuGuncelle();

    private void LkpHayvan_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Clear)
            lkpHayvan.EditValue = null;
    }
}
