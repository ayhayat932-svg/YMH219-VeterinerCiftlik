using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Kuralların ürettiği uyarılar. Kayıt ekranı değildir: uyarı elle girilmez, kurallar üretir;
/// kullanıcı okundu işaretler ya da siler.
/// </summary>
public partial class UyariListeForm : XtraForm
{
    private readonly UyariServisi _servis = new();

    /// <summary>Okunmamış uyarı sayısı değişince ana form Ribbon'daki sayıyı günceller.</summary>
    public event EventHandler? UyarilarDegisti;

    public UyariListeForm()
    {
        InitializeComponent();
        Gorunum.TabloyuDuzenle(gridView);
        Gorunum.OneCikar(btnKurallar, "icon builder/actions_refresh");
        Gorunum.IkonVer(btnOkundu, "icon builder/actions_check");
        Gorunum.IkonVer(btnTumunuOkundu, "icon builder/actions_checkcircled");
        Gorunum.IkonVer(btnSil, "icon builder/actions_trash");
        Gorunum.IkonVer(btnYorum, "icon builder/actions_comment");
        gridControl.Resize += (_, _) => { if (gridControl.DataSource is not null) MesajSutununuGenislet(); };

        TarihSutunuEkle("Tarih", "Tarih");
        EnumSutunuEkle<OnemDerecesi>("OnemDerecesi", "Önem");
        EnumSutunuEkle<UyariTuru>("Tur", "Tür");
        SutunEkle("Hayvan.KupeNo", "Hayvan / Sürü");
        SutunEkle("Padok.Ad", "Padok");
        SutunEkle("Mesaj", "Uyarı");
        // "Okundu" sütunu yok: okunmamış uyarılar kalın yazılır (GridView_RowCellStyle).

        // Uzun uyarı metni satır içinde alt satıra kayarak tamamı görünsün.
        var cokSatirli = new RepositoryItemMemoEdit { WordWrap = true };
        gridControl.RepositoryItems.Add(cokSatirli);
        gridView.Columns["Mesaj"].ColumnEdit = cokSatirli;

        // Yapay zeka yorumu bir sütunda değil, her uyarının altında tablonun tam genişliğinde
        // "önizleme satırı" (preview) olarak gösterilir: uzun paragraflar dar sütuna sıkışmaz.
        gridView.OptionsView.ShowPreview = true;
        gridView.OptionsView.AutoCalcPreviewLineCount = true;
        gridView.PreviewFieldName = "AIYorumu";
        gridView.PreviewIndent = 24;
        gridView.CalcPreviewText += GridView_CalcPreviewText;

        gridView.RowCellStyle += GridView_RowCellStyle;
        gridView.FocusedRowObjectChanged += (_, _) => ButonlariGuncelle();
        gridView.SelectionChanged += (_, _) => ButonlariGuncelle();

        // Kuralların ne zaman uyardığı, "Kurallar" butonunun ipucunda.
        btnKurallar.SuperTip = KurallarIpucu();

        if (!_servis.YapayZekaHazir)
        {
            btnYorum.Enabled = false;
            btnYorum.ToolTip = "Yapay zeka kapalı: API anahtarı tanımlı değil (README > Yapay zeka kurulumu).";
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;
        ListeyiYenile();
        Gorunum.AramaEkle(pnlUst, gridControl, gridView);
    }

    /// <summary>
    /// Uyarı metni sütunu tablonun kalan genişliğini doldurur (sağda boşluk kalmaz); en az 560 piksel,
    /// uzun metin alt satıra kayar. BestFit uzun metni tek satıra sığdırmaya çalıştığı için genişlik elle verilir.
    /// </summary>
    private void MesajSutununuGenislet()
    {
        var mesaj = gridView.Columns["Mesaj"];
        int digerleri = gridView.VisibleColumns.Where(c => c != mesaj).Sum(c => c.VisibleWidth);
        int kalan = gridControl.ClientSize.Width - digerleri - SystemInformation.VerticalScrollBarWidth - 40;
        mesaj.Width = Math.Max(560, kalan);
    }

    /// <summary>Ana form bu sekmeye dönüldüğünde çağırır (açılıştaki kontrol sonrası güncel olsun).</summary>
    public void ListeyiYenile()
    {
        try
        {
            gridControl.DataSource = _servis.Listele(chkOkunanlar.Checked);
            gridView.BestFitColumns();
            MesajSutununuGenislet();
            ButonlariGuncelle();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    // ---- Sütunlar ----

    private GridColumn SutunEkle(string alan, string baslik) => gridView.Columns.AddVisible(alan, baslik);

    private void TarihSutunuEkle(string alan, string baslik)
    {
        GridColumn sutun = SutunEkle(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
    }

    private void EnumSutunuEkle<TEnum>(string alan, string baslik) where TEnum : struct, Enum
    {
        var editor = new RepositoryItemImageComboBox();
        editor.Items.AddEnum(typeof(TEnum));
        gridControl.RepositoryItems.Add(editor);
        SutunEkle(alan, baslik).ColumnEdit = editor;
    }

    // ---- Görünüm ----

    /// <summary>Önem renkli ve kalın; okunmamış uyarıların türü ve hayvanı da kalın (uzun metin normal kalır, okunaklı olsun).</summary>
    private void GridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is not Uyari uyari)
            return;

        if (!uyari.OkunduMu && e.Column.FieldName is "Tur" or "Hayvan.KupeNo")
            e.Appearance.FontStyleDelta = FontStyle.Bold;

        if (e.Column.FieldName == "OnemDerecesi")
            Gorunum.Boya(e, Gorunum.OnemRengi(uyari.OnemDerecesi));
    }

    private void GridView_CalcPreviewText(object sender, CalcPreviewTextEventArgs e)
    {
        e.PreviewText = gridView.GetRow(e.RowHandle) is Uyari { AIYorumu: string yorum }
            ? "Yapay zeka yorumu: " + yorum
            : "";
    }

    private SuperToolTip KurallarIpucu()
    {
        var ipucu = new SuperToolTip();
        ipucu.Items.AddTitle("Uyarı kuralları");
        foreach (UyariKurali kural in UyariServisi.Kurallar)
            ipucu.Items.Add($"• {kural.Aciklama}");
        return ipucu;
    }

    // ---- İşlemler ----

    private List<int> SeciliIdler() =>
        gridView.GetSelectedRows().Select(gridView.GetRow).OfType<Uyari>().Select(u => u.Id).ToList();

    private void ButonlariGuncelle()
    {
        bool secili = gridView.SelectedRowsCount > 0;
        btnOkundu.Enabled = secili;
        btnSil.Enabled = secili;
    }

    private void Degisti()
    {
        ListeyiYenile();
        UyarilarDegisti?.Invoke(this, EventArgs.Empty);
    }

    private void BtnKurallar_Click(object sender, EventArgs e)
    {
        try
        {
            int yeni = _servis.KurallariCalistir();
            Degisti();
            XtraMessageBox.Show(this, yeni == 0 ? "Yeni uyarı yok." : $"{yeni} yeni uyarı eklendi.",
                "Kurallar çalıştırıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    /// <summary>Yorumu olmayan okunmamış uyarılar için yapay zekadan açıklama ister (ekran donmaz).</summary>
    private async void BtnYorum_Click(object sender, EventArgs e)
    {
        btnYorum.Enabled = false;
        btnYorum.Text = "Yorumlar isteniyor...";
        try
        {
            int sayi = await _servis.YorumlariOlusturAsync();
            if (IsDisposed)
                return;
            Degisti();
            XtraMessageBox.Show(this, sayi == 0 ? "Yorum bekleyen uyarı yok." : $"{sayi} uyarıya yapay zeka yorumu eklendi.",
                "Yapay zeka", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                Mesajlar.Hata(this, ex);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnYorum.Text = "Yapay Zeka Yorumu Al";
                btnYorum.Enabled = true;
            }
        }
    }

    private void BtnOkundu_Click(object sender, EventArgs e) => Islem(() => _servis.OkunduIsaretle(SeciliIdler()));

    private void BtnTumunuOkundu_Click(object sender, EventArgs e) => Islem(_servis.TumunuOkunduIsaretle);

    private void BtnSil_Click(object sender, EventArgs e)
    {
        List<int> idler = SeciliIdler();
        if (Mesajlar.Onayla(this, $"Seçili {idler.Count} uyarı silinsin mi?"))
            Islem(() => _servis.Sil(idler));
    }

    private void ChkOkunanlar_CheckedChanged(object sender, EventArgs e) => ListeyiYenile();

    private void Islem(Action islem)
    {
        try
        {
            islem();
            Degisti();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }
}
