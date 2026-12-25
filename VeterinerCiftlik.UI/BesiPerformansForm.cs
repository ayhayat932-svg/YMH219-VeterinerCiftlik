using System.Diagnostics;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraReports.UI;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Seçilen dönem için hayvan bazında besi performansı: günlük canlı ağırlık artışı ve yem dönüşüm oranı.
/// Kayıt ekranı değil, salt okunur bir rapor ekranıdır; sonuç Excel'e aktarılabilir.
/// </summary>
public partial class BesiPerformansForm : XtraForm
{
    private readonly BesiPerformansServisi _servis = new();
    private List<BesiPerformansSatiri> _satirlar = new();
    private readonly GridColumn _colYdo;

    // Son hesaplamanın seçimleri: rapor başlığı tablodaki verilerle aynı dönemi göstersin.
    private DateTime _hesaplananBaslangic, _hesaplananBitis;
    private string? _hesaplananGrup;

    public BesiPerformansForm()
    {
        InitializeComponent();
        Gorunum.OneCikar(btnHesapla, "icon builder/actions_refresh");
        Gorunum.IkonVer(btnExcel, "xaf/action_export_toxls");
        Gorunum.IkonVer(btnRapor, "spreadsheet/printpreview");
        Gorunum.TabloyuDuzenle(gridView);
        gridView.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName is "Artis" or "GunlukArtis" && gridView.GetRow(e.RowHandle) is BesiPerformansSatiri satir)
                Gorunum.Boya(e, Gorunum.ArtisRengi(satir.GunlukArtis, satir.Kategori, satir.BesiGrubunda));
        };

        SutunEkle("KupeNo", "Hayvan / Sürü").Summary.Add(SummaryItemType.Count, "KupeNo", "{0} kayıt");
        SutunEkle("Adet", "Adet").Summary.Add(SummaryItemType.Sum, "Adet", "{0} hayvan"); // Sürüde kilolar ve yem hayvan başı ortalamadır.
        SutunEkle("Tur", "Tür");
        SutunEkle("Grup", "Şu Anki Grup");
        SutunEkle("BaslangicTarihi", "Ölçüm Başı", "dd.MM.yyyy", FormatType.DateTime);
        SutunEkle("BaslangicKilo", "Baş Kilo", "{0:n2} kg");
        SutunEkle("BitisTarihi", "Ölçüm Sonu", "dd.MM.yyyy", FormatType.DateTime);
        SutunEkle("BitisKilo", "Son Kilo", "{0:n2} kg");
        SutunEkle("Gun", "Gün");
        SutunEkle("Artis", "Artış", "{0:n2} kg").Summary.Add(SummaryItemType.Sum, "Artis", "{0:n1} kg");
        SutunEkle("GunlukArtis", "Günlük Artış", "{0:n3} kg/gün").Summary.Add(SummaryItemType.Average, "GunlukArtis", "Ort: {0:n3}");
        SutunEkle("TuketilenYemKg", "Yediği Yem", "{0:n1} kg").Summary.Add(SummaryItemType.Sum, "TuketilenYemKg", "{0:n1} kg");
        SutunEkle("YemMaliyeti", "Yem Maliyeti", "{0:n2} TL").Summary.Add(SummaryItemType.Sum, "YemMaliyeti", "{0:n2} TL");
        _colYdo = SutunEkle("YemDonusumOrani", "YDO", "{0:n2}");
        _colYdo.ToolTip = "Yem dönüşüm oranı: 1 kg canlı ağırlık artışı için harcanan yem (kg). Düşük olması iyidir.";
        _colYdo.Summary.Add(SummaryItemType.Custom, "YemDonusumOrani", "Sürü: {0:n2}");
        SutunEkle("KiloBasinaMaliyet", "1 kg Artış Maliyeti", "{0:n2} TL");
        gridView.CustomSummaryCalculate += GridView_CustomSummaryCalculate;

        // Varsayılan: sadece besi grupları (grup seçilirse o grup gösterilir).
        _chkSadeceBesi = new CheckEdit { Name = "chkSadeceBesi", Text = "Sadece besi grupları", Checked = true, AutoSizeInLayoutControl = true };
        _chkSadeceBesi.Properties.AutoWidth = true;
        _chkSadeceBesi.Location = new Point(btnRapor.Right + 16, lkpGrup.Top + (lkpGrup.Height - _chkSadeceBesi.Height) / 2);
        _chkSadeceBesi.CheckedChanged += (_, _) => Hesapla();
        pnlUst.Controls.Add(_chkSadeceBesi);
        lkpGrup.EditValueChanged += (_, _) => _chkSadeceBesi.Enabled = lkpGrup.EditValue is null;

        dtBaslangic.EditValue = DateTime.Today.AddDays(-30);
        dtBitis.EditValue = DateTime.Today;
        dtBaslangic.Properties.MaxValue = DateTime.Today;
        dtBitis.Properties.MaxValue = DateTime.Today;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        try
        {
            lkpGrup.Properties.DataSource = new GrupServisi().Listele();
            Hesapla();
            Gorunum.AramaEkle(pnlUst, gridControl, gridView);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private GridColumn SutunEkle(string alan, string baslik, string bicim = "", FormatType tur = FormatType.Custom)
    {
        GridColumn sutun = gridView.Columns.AddVisible(alan, baslik);
        if (bicim != "")
        {
            sutun.DisplayFormat.FormatType = tur;
            sutun.DisplayFormat.FormatString = bicim;
        }
        return sutun;
    }

    private void Hesapla()
    {
        if (dtBaslangic.EditValue is not DateTime baslangic || dtBitis.EditValue is not DateTime bitis)
        {
            XtraMessageBox.Show(this, "Başlangıç ve bitiş tarihini seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _satirlar = _servis.Hesapla(baslangic, bitis, lkpGrup.EditValue as int?, _chkSadeceBesi.Checked);
            (_hesaplananBaslangic, _hesaplananBitis) = (baslangic, bitis);
            _hesaplananGrup = (lkpGrup.GetSelectedDataRow() as Grup)?.Ad;

            gridControl.DataSource = _satirlar;
            gridView.BestFitColumns(); // Sütunları içeriğe ve alt toplamlara göre genişletir.
            btnExcel.Enabled = btnRapor.Enabled = _satirlar.Count > 0;
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    /// <summary>YDO sütununun alt toplamı: sürü YDO'su (hesap servistedir, rapor da aynısını kullanır).</summary>
    private void GridView_CustomSummaryCalculate(object sender, CustomSummaryEventArgs e)
    {
        if (e.Item is GridSummaryItem { FieldName: "YemDonusumOrani" } && e.SummaryProcess == CustomSummaryProcess.Finalize)
            e.TotalValue = BesiPerformansServisi.SuruYemDonusumOrani(_satirlar);
    }

    private readonly CheckEdit _chkSadeceBesi;

    private void BtnHesapla_Click(object sender, EventArgs e) => Hesapla();

    private void BtnExcel_Click(object sender, EventArgs e)
    {
        using var pencere = new XtraSaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"BesiPerformansi_{dtBaslangic.EditValue:yyyyMMdd}-{dtBitis.EditValue:yyyyMMdd}.xlsx"
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            gridControl.ExportToXlsx(pencere.FileName);
            if (Mesajlar.Onayla(this, $"Rapor kaydedildi:\n{pencere.FileName}\n\nDosya açılsın mı?"))
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    /// <summary>XtraReports önizleme penceresi: yazdırma, PDF / Excel'e aktarma, sayfa ayarı oradan yapılır.</summary>
    private void BtnRapor_Click(object sender, EventArgs e)
    {
        try
        {
            var rapor = new BesiPerformansRaporu(_satirlar, _hesaplananBaslangic, _hesaplananBitis, _hesaplananGrup);
            rapor.CreateDocument(); // Sayfaları önizleme açılmadan hazırla; pencere boş açılmasın.
            using var onizleme = new ReportPrintTool(rapor);
            onizleme.ShowRibbonPreviewDialog();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void LkpGrup_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Clear)
            lkpGrup.EditValue = null;
    }
}
