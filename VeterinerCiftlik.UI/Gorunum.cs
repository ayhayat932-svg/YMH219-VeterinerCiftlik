using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using DevExpress.Images;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Ekranların ortak görünüm kuralları tek yerde: ikonlar, öne çıkan buton, renklerin anlamı ve tablo düzeni.
/// Böylece aynı anlam (ör. kilo kaybı) her ekranda aynı renkle görünür.
/// </summary>
internal static class Gorunum
{
    // ---- Renklerin anlamı (temanın renkleri: tema değişince bunlar da uyum sağlar) ----

    internal static Color Iyi => DXSkinColors.ForeColors.Information;
    internal static Color Dikkat => DXSkinColors.ForeColors.Warning;
    internal static Color Kotu => DXSkinColors.ForeColors.Critical;

    /// <summary>Grafiklerin çizgi ve çubuk rengi (pencere başlığındaki mavi).</summary>
    internal static readonly Color GrafikRengi = Color.FromArgb(0, 103, 192);

    /// <summary>Yüksek ve kritik kırmızı, orta turuncu; düşük önem renksizdir.</summary>
    internal static Color? OnemRengi(OnemDerecesi onem) => onem switch
    {
        >= OnemDerecesi.Yuksek => Kotu,
        OnemDerecesi.Orta => Dikkat,
        _ => null
    };

    /// <summary>
    /// Günlük canlı ağırlık artışı: kayıp kırmızı, uyarı kuralındaki eşiği geçen artış yeşil.
    /// <paramref name="besi"/> true ise eşiğin altında kalan artış da turuncu olur (besideki hayvan için yavaştır).
    /// </summary>
    internal static Color? ArtisRengi(decimal? gunlukArtis, HayvanKategorisi? kategori, bool besi)
    {
        if (gunlukArtis is not decimal artis)
            return null;
        if (artis < 0)
            return Kotu;
        if (kategori is not HayvanKategorisi k || UyariEsikleri.EnDusukGunlukArtis(k) is not decimal esik)
            return null; // Tek tırnaklılarda (at) eşik yoktur.
        if (artis >= esik)
            return Iyi;
        return besi ? Dikkat : null;
    }

    /// <summary>Hücreyi verilen renkle ve kalın yazar; renk null ise dokunmaz.</summary>
    internal static void Boya(RowCellStyleEventArgs e, Color? renk)
    {
        if (renk is not Color r)
            return;
        e.Appearance.ForeColor = r;
        e.Appearance.FontStyleDelta = FontStyle.Bold;
    }

    /// <summary>Kartların başlık ve açıklaması: siyahtan hafif, ama rahat okunan gri.</summary>
    internal static readonly Color IkincilYazi = Color.FromArgb(96, 96, 96);

    // ---- İkonlar ve butonlar ----

    /// <summary>DevExpress'in hazır ikon kütüphanesinden ikon, ör. "icon builder/actions_add".</summary>
    internal static SvgImage Ikon(string yol) => ImageResourceCache.Default.GetSvgImage(Anahtar(yol));

    /// <summary>Kütüphanedeki anahtar biçimi: "svgimages/icon%20builder/actions_add.svg"</summary>
    private static string Anahtar(string yol) => $"svgimages/{yol.Replace(" ", "%20")}.svg";

    internal static void IkonVer(SimpleButton buton, string yol)
    {
        buton.ImageOptions.SvgImage = Ikon(yol);
        buton.ImageOptions.SvgImageSize = new Size(16, 16);
        buton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter; // İkon yazının hemen yanında dursun.
        buton.ImageOptions.ImageToTextIndent = 6;
    }

    /// <summary>Ekranın asıl işini yapan buton (Yeni, Kaydet, Hesapla) temanın ana rengiyle öne çıkar; ikonu da yazısı gibi beyazdır.</summary>
    internal static void OneCikar(SimpleButton buton, string yol)
    {
        IkonVer(buton, yol);
        SvgImage renkli = buton.ImageOptions.SvgImage, beyaz = BeyazIkon(yol);
        buton.Appearance.BackColor = DXSkinColors.FillColors.Primary;

        void Uygula()
        {
            // Kullanılamayan buton (ör. hayvan seçilmeden "Yeni") öne çıkmaz, diğerleri gibi soluk görünür.
            buton.Appearance.Options.UseBackColor = buton.Enabled;
            buton.ImageOptions.SvgImage = buton.Enabled ? beyaz : renkli;
            buton.ImageOptions.SvgImageColorizationMode = buton.Enabled ? SvgImageColorizationMode.None : SvgImageColorizationMode.Default;
        }
        buton.EnabledChanged += (_, _) => Uygula();
        Uygula();
    }

    /// <summary>İkonun SVG metnindeki bütün renkleri beyaza çevirir (renkli ikon mavi butonda okunmuyor).</summary>
    private static SvgImage BeyazIkon(string yol)
    {
        // Akış kütüphanenin önbelleğindedir ve paylaşılır: başa sarılır, kapatılmaz.
        Stream kaynak = ImageResourceCache.Default.GetResource(Anahtar(yol));
        kaynak.Position = 0;
        using var okuyucu = new StreamReader(kaynak, leaveOpen: true);
        string svg = Regex.Replace(okuyucu.ReadToEnd(), "#[0-9A-Fa-f]{6}", "#FFFFFF");
        return SvgImage.FromStream(new MemoryStream(Encoding.UTF8.GetBytes(svg)));
    }

    // ---- Tablolar ----

    /// <summary>
    /// Bütün tablolarda ortak düzen: gruplama alanı kapalıdır (başlığa sağ tıklanınca açılabilir),
    /// sayı sütunlarının başlığı da sayılar gibi sağa yaslanır.
    /// </summary>
    internal static void TabloyuDuzenle(GridView tablo)
    {
        tablo.OptionsView.ShowGroupPanel = false;
        tablo.OptionsFind.FindNullPrompt = "Ara...";
        tablo.OptionsFind.ShowFindButton = false;
        tablo.OptionsFind.ShowClearButton = false;
        tablo.OptionsFind.ShowCloseButton = false;
        tablo.DataSourceChanged += (_, _) =>
        {
            foreach (GridColumn sutun in tablo.Columns)
                if (sutun.ColumnEdit is null && SayiMi(sutun.ColumnType))
                    sutun.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
        };
    }

    private static bool SayiMi(Type tur)
    {
        tur = Nullable.GetUnderlyingType(tur) ?? tur;
        return tur == typeof(int) || tur == typeof(decimal) || tur == typeof(double);
    }

    /// <summary>
    /// Butonların bulunduğu üst panelin sağına arama kutusu koyar; tablonun üstünde ayrı bir arama satırı yer kaplamaz.
    /// Panelde yer kalmadıysa (küçük ekran) kutu gizlenir, tablonun kendi arama satırı açılır.
    /// </summary>
    internal static void AramaEkle(PanelControl panel, GridControl grid, GridView tablo)
    {
        var arama = new SearchControl { Name = "srcArama", Client = grid };
        arama.Properties.NullValuePrompt = "Ara...";
        panel.Controls.Add(arama);

        bool yerlestiriliyor = false;
        void Yerlestir()
        {
            if (yerlestiriliyor || panel.ClientSize.Width == 0)
                return;
            yerlestiriliyor = true;

            int bosluk = panel.LogicalToDeviceUnits(12);
            int doluSag = panel.Controls.Cast<Control>().Where(k => k != arama && k.Visible).Select(k => k.Right).DefaultIfEmpty().Max();
            int genislik = Math.Min(panel.LogicalToDeviceUnits(240), panel.ClientSize.Width - doluSag - 3 * bosluk);
            bool sigiyor = genislik >= panel.LogicalToDeviceUnits(120);

            arama.Visible = sigiyor && grid.Visible;
            if (sigiyor)
                arama.SetBounds(panel.ClientSize.Width - bosluk - genislik, (panel.ClientSize.Height - arama.Height) / 2, genislik, arama.Height);
            if (tablo.OptionsFind.AlwaysVisible == sigiyor)
            {
                // Tablo bir arama kutusuna bağlıyken kendi arama satırını göstermez.
                arama.Client = sigiyor ? grid : null;
                tablo.OptionsFind.AlwaysVisible = !sigiyor;
            }

            yerlestiriliyor = false;
        }

        panel.Layout += (_, _) => Yerlestir(); // Pencere boyutu ya da paneldeki kontroller değişince.
        grid.VisibleChanged += (_, _) => Yerlestir();
        Yerlestir();
    }
}
