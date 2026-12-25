using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Ana sayfadaki özet kartı: solda ikon, sağda başlık, büyük sayı ve kısa açıklama.
/// Kartın herhangi bir yerine tıklanınca <see cref="Tiklandi"/> çalışır.
/// </summary>
public class OzetKarti : PanelControl
{
    private readonly LabelControl _lblBaslik = Yazi(18), _lblDeger = Yazi(38), _lblAciklama = Yazi(18);

    public event EventHandler? Tiklandi;

    public OzetKarti(string baslik, string ikon)
    {
        BorderStyle = BorderStyles.Simple;
        Dock = DockStyle.Fill;
        Cursor = Cursors.Hand;
        Padding = new Padding(LogicalToDeviceUnits(12), LogicalToDeviceUnits(8), LogicalToDeviceUnits(8), LogicalToDeviceUnits(8));

        _lblBaslik.Text = baslik;
        _lblBaslik.Appearance.ForeColor = Gorunum.IkincilYazi;
        _lblDeger.Appearance.FontSizeDelta = 12;
        _lblDeger.Appearance.FontStyleDelta = FontStyle.Bold;
        _lblAciklama.Appearance.ForeColor = Gorunum.IkincilYazi;

        int boyut = LogicalToDeviceUnits(36);
        var resim = new SvgImageBox
        {
            SvgImage = Gorunum.Ikon(ikon),
            SizeMode = SvgImageSizeMode.Squeeze,
            Dock = DockStyle.Left,
            Width = boyut + LogicalToDeviceUnits(12),
            Padding = new Padding(0, 0, LogicalToDeviceUnits(12), 0)
        };

        // Son eklenen önce yerleşir: ikon solda, sonra yukarıdan aşağıya başlık, sayı, açıklama.
        Controls.Add(_lblAciklama);
        Controls.Add(_lblDeger);
        Controls.Add(_lblBaslik);
        Controls.Add(resim);

        Click += (_, _) => Tiklandi?.Invoke(this, EventArgs.Empty);
        foreach (Control c in Controls)
            c.Click += (_, _) => Tiklandi?.Invoke(this, EventArgs.Empty);
    }

    /// <param name="renk">Sayının rengi (ör. yüksek önemli uyarı varsa kırmızı); null ise normal yazı rengi.</param>
    public void Goster(string deger, string aciklama, Color? renk = null)
    {
        _lblDeger.Text = deger;
        _lblDeger.Appearance.ForeColor = renk ?? Color.Empty;
        _lblAciklama.Text = aciklama;
        _lblAciklama.ToolTip = aciklama; // Dar kartta sonu kesilirse tamamı ipucunda okunur.
    }

    private static LabelControl Yazi(int yukseklik)
    {
        var yazi = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Top };
        yazi.Height = yazi.LogicalToDeviceUnits(yukseklik);
        yazi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        yazi.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        yazi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
        return yazi;
    }
}
