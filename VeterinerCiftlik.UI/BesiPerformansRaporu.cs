using System.Drawing;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Besi performansının yazdırılabilir raporu (DevExpress XtraReports).
/// XtraReport'tan türer; bantlar (başlık, sütun başlıkları, satırlar, toplamlar, sayfa altı) kodla kurulur.
/// Önizleme penceresinden yazdırılabilir, PDF / Excel'e aktarılabilir.
/// </summary>
public class BesiPerformansRaporu : XtraReport
{
    /// <summary>Bir rapor sütunu: başlık, değer ifadesi, genişlik (1/100 inç) ve hizalama.</summary>
    private record Sutun(string Baslik, string Ifade, float Genislik, bool Sayi = true, string Bicim = "");

    // Satır değerleri [Alan] ifadeleriyle BesiPerformansSatiri nesnesinden okunur.
    private static readonly Sutun[] Sutunlar =
    {
        new("Hayvan / Sürü", "[KupeNo]", 85, Sayi: false),
        new("Grup", "[Grup]", 120, Sayi: false),
        new("Ölçüm Aralığı", "FormatString('{0:dd.MM.yy} - {1:dd.MM.yy}', [BaslangicTarihi], [BitisTarihi])", 125, Sayi: false),
        new("Gün", "[Gun]", 45),
        new("Baş (kg)", "[BaslangicKilo]", 75, Bicim: "{0:n2}"),
        new("Son (kg)", "[BitisKilo]", 75, Bicim: "{0:n2}"),
        new("Artış (kg)", "[Artis]", 75, Bicim: "{0:n1}"),
        new("Günlük Artış", "[GunlukArtis]", 90, Bicim: "{0:n3}"),
        new("Yediği Yem (kg)", "[TuketilenYemKg]", 100, Bicim: "{0:n1}"),
        new("YDO", "[YemDonusumOrani]", 60, Bicim: "{0:n2}"),
        new("Yem Maliyeti (TL)", "[YemMaliyeti]", 115, Bicim: "{0:n2}"),
        new("1 kg Artış (TL)", "[KiloBasinaMaliyet]", 105, Bicim: "{0:n2}")
    };

    private static readonly Color Lacivert = Color.FromArgb(31, 56, 100);
    private static readonly Color AcikGri = Color.FromArgb(242, 242, 242);

    /// <summary>Satır yüksekliği (1/100 inç).</summary>
    private const float SatirYuksekligi = 24;

    public BesiPerformansRaporu(List<BesiPerformansSatiri> satirlar, DateTime baslangic, DateTime bitis, string? grupAdi)
    {
        Landscape = true;
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(40, 40, 40, 40);
        Font = new DXFont("Segoe UI", 8.5f);
        DataSource = satirlar;

        // Satırlarda bir koyu bir açık arka plan (okumayı kolaylaştırır).
        StyleSheet.Add(new XRControlStyle { Name = "CiftSatir", BackColor = AcikGri });

        Bands.AddRange(new Band[]
        {
            RaporBasligi(satirlar, baslangic, bitis, grupAdi),
            new PageHeaderBand { HeightF = SatirYuksekligi, Controls = { BaslikSatiri() } },
            new DetailBand { HeightF = SatirYuksekligi, Controls = { DegerSatiri() } },
            new ReportFooterBand { HeightF = SatirYuksekligi + 10, Controls = { ToplamSatiri(satirlar) } },
            SayfaAlti(),
            new TopMarginBand { HeightF = 40 },
            new BottomMarginBand { HeightF = 40 }
        });
    }

    // ---- Bantlar ----

    private static ReportHeaderBand RaporBasligi(List<BesiPerformansSatiri> satirlar, DateTime baslangic, DateTime bitis, string? grupAdi)
    {
        decimal? suruYdo = BesiPerformansServisi.SuruYemDonusumOrani(satirlar);

        var baslik = new XRLabel
        {
            Text = "Besi Performans Raporu",
            Font = new DXFont("Segoe UI", 16, DXFontStyle.Bold),
            ForeColor = Lacivert,
            BoundsF = new RectangleF(0, 0, 700, 34)
        };
        var bilgi = new XRLabel
        {
            Text = $"Dönem: {baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy}     Grup: {grupAdi ?? "Tüm gruplar"}     " +
                   $"Hayvan: {satirlar.Count}     Sürü YDO: {(suruYdo is decimal y ? y.ToString("n2") : "-")}",
            Font = new DXFont("Segoe UI", 9.5f),
            BoundsF = new RectangleF(0, 38, 900, 20)
        };
        var tarih = new XRLabel
        {
            Text = $"Hazırlanma: {DateTime.Now:dd.MM.yyyy HH:mm}",
            TextAlignment = TextAlignment.TopRight,
            ForeColor = Color.Gray,
            BoundsF = new RectangleF(800, 8, ToplamGenislik - 800, 20)
        };
        var aciklama = new XRLabel
        {
            Text = "YDO (yem dönüşüm oranı): 1 kg canlı ağırlık artışı için harcanan yem (kg); düşük olması iyidir. " +
                   "Sürü YDO = toplam yem / toplam artış.",
            Font = new DXFont("Segoe UI", 8),
            ForeColor = Color.Gray,
            BoundsF = new RectangleF(0, 60, ToplamGenislik, 18)
        };

        return new ReportHeaderBand { HeightF = 90, Controls = { baslik, bilgi, tarih, aciklama } };
    }

    private static XRTable BaslikSatiri()
    {
        XRTable tablo = Tablo(s => new XRTableCell
        {
            Text = s.Baslik,
            TextAlignment = s.Sayi ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
        });
        tablo.BackColor = Lacivert;
        tablo.ForeColor = Color.White;
        tablo.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Bold);
        return tablo;
    }

    private static XRTable DegerSatiri()
    {
        XRTable tablo = Tablo(s =>
        {
            var hucre = new XRTableCell
            {
                TextAlignment = s.Sayi ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft,
                TextFormatString = s.Bicim
            };
            // ExpressionBinding: hücrenin Text'i, her satırda verilen ifadeden hesaplanır.
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", s.Ifade));
            return hucre;
        });
        tablo.EvenStyleName = "CiftSatir";
        tablo.Borders = BorderSide.Bottom;
        tablo.BorderColor = Color.Gainsboro;
        return tablo;
    }

    /// <summary>Rapor sonu: toplamlar XRSummary ile rapor boyunca hesaplanır; sürü YDO servisle aynı hesaptır.</summary>
    private static XRTable ToplamSatiri(List<BesiPerformansSatiri> satirlar)
    {
        decimal? suruYdo = BesiPerformansServisi.SuruYemDonusumOrani(satirlar);
        var ozelToplamlar = new Dictionary<string, (string Ifade, string Bicim)>
        {
            ["[KupeNo]"] = ("'Toplam'", ""),
            ["[Grup]"] = ("sumCount([KupeNo])", "{0} kayıt"),
            ["[Artis]"] = ("sumSum([Artis])", "{0:n1}"),
            ["[GunlukArtis]"] = ("sumAvg([GunlukArtis])", "Ort: {0:n3}"),
            ["[TuketilenYemKg]"] = ("sumSum([TuketilenYemKg])", "{0:n1}"),
            ["[YemMaliyeti]"] = ("sumSum([YemMaliyeti])", "{0:n2}")
        };

        XRTable tablo = Tablo(s =>
        {
            var hucre = new XRTableCell { TextAlignment = s.Sayi ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft };

            if (s.Ifade == "[YemDonusumOrani]")
                hucre.Text = suruYdo is decimal y ? y.ToString("n2") : "";
            else if (ozelToplamlar.TryGetValue(s.Ifade, out var toplam))
            {
                hucre.Summary = new XRSummary { Running = SummaryRunning.Report };
                hucre.TextFormatString = toplam.Bicim;
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", toplam.Ifade));
            }
            return hucre;
        });
        tablo.LocationF = new PointF(0, 6);
        tablo.Font = new DXFont("Segoe UI", 8.5f, DXFontStyle.Bold);
        tablo.Borders = BorderSide.Top;
        tablo.BorderColor = Lacivert;
        tablo.BorderWidth = 2;
        return tablo;
    }

    private static PageFooterBand SayfaAlti()
    {
        var program = new XRLabel
        {
            Text = "Veteriner Çiftlik Yönetim Sistemi",
            ForeColor = Color.Gray,
            BoundsF = new RectangleF(0, 6, 400, 20)
        };
        var sayfa = new XRPageInfo
        {
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.TopRight,
            ForeColor = Color.Gray,
            BoundsF = new RectangleF(ToplamGenislik - 200, 6, 200, 20)
        };
        return new PageFooterBand { HeightF = 30, Controls = { program, sayfa } };
    }

    // ---- Yardımcılar ----

    private static float ToplamGenislik => Sutunlar.Sum(s => s.Genislik);

    /// <summary>Her sütun için bir hücresi olan tek satırlık tablo kurar; hücreyi çağıran belirler.</summary>
    private static XRTable Tablo(Func<Sutun, XRTableCell> hucreOlustur)
    {
        var tablo = new XRTable { BoundsF = new RectangleF(0, 0, ToplamGenislik, SatirYuksekligi) };
        var satir = new XRTableRow();

        foreach (Sutun s in Sutunlar)
        {
            XRTableCell hucre = hucreOlustur(s);
            hucre.WidthF = s.Genislik;
            hucre.Padding = new PaddingInfo(4, 4, 0, 0);
            satir.Cells.Add(hucre);
        }

        tablo.Rows.Add(satir);
        return tablo;
    }
}
