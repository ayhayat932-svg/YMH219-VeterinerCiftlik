using DevExpress.Images;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Uygulamanın ana penceresi.
/// RibbonForm: DevExpress'in Office tarzı şeritli (ribbon) menüye sahip form sınıfı.
/// Diğer ekranlar bu formun içinde sekme olarak açılır (XtraTabbedMdiManager).
/// </summary>
public partial class AnaForm : RibbonForm
{
    /// <summary>Hangi buton hangi ekranı açar. Yeni ekran eklemek için buraya bir satır yazmak yeterlidir.</summary>
    private readonly Dictionary<BarItem, Action> _ekranlar;

    /// <summary>Sağ altta beliren bildirim kutusu (DevExpress AlertControl).</summary>
    private readonly AlertControl _bildirim;

    public AnaForm()
    {
        InitializeComponent();
        _ekranlar = new Dictionary<BarItem, Action>
        {
            [btnHayvanlar] = FormAc<HayvanListeForm>,
            [btnGruplar] = FormAc<GrupListeForm>,
            [btnPadoklar] = FormAc<PadokListeForm>,
            [btnHayvanTurleri] = FormAc<HayvanTuruListeForm>,
            [btnYemler] = FormAc<YemListeForm>,
            [btnRasyonlar] = FormAc<RasyonListeForm>,
            [btnTartimlar] = FormAc<TartimListeForm>,
            [btnLaktasyonlar] = FormAc<LaktasyonListeForm>,
            [btnSutKayitlari] = FormAc<SutKaydiListeForm>,
            [btnYemlemeler] = FormAc<YemlemeListeForm>,
            [btnBesiPerformansi] = FormAc<BesiPerformansForm>,
            [btnSaglikKayitlari] = FormAc<SaglikKaydiListeForm>,
            [btnAsiKayitlari] = FormAc<AsiKaydiListeForm>,
            [btnTohumlamalar] = FormAc<TohumlamaListeForm>,
            [btnUyarilar] = UyarilariAc,
            [btnAsistan] = FormAc<AsistanForm>,
            [btnRaporlar] = FormAc<AIRaporlariForm>
        };
        tabbedMdiManager.SelectedPageChanged += (_, _) =>
        {
            (ActiveMdiChild as ListeFormTemel)?.SekmeyeDonuldu();
            (ActiveMdiChild as UyariListeForm)?.ListeyiYenile();
            (ActiveMdiChild as AIRaporlariForm)?.ListeyiYenile();
        };
        IkonlariYukle();
        lblTarih.Caption = DateTime.Today.ToString("dd MMMM yyyy, dddd");

        _bildirim = new AlertControl(components) { AutoFormDelay = 8000 };
        _bildirim.AlertClick += Bildirim_AlertClick;
    }

    /// <summary>
    /// Pencere ekrana geldikten sonra açılış işleri yapılır (açılış beklemesin diye OnShown'da):
    /// önce uyarı kuralları, sonra arka planda yapay zeka işleri. Yapay zeka cevabı beklenirken program kullanılabilir.
    /// </summary>
    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        var uyariServisi = new UyariServisi();
        try
        {
            int yeni = uyariServisi.KurallariCalistir();
            UyariSayisiniGuncelle();
            if (yeni > 0)
                _bildirim.Show(this, "Yeni uyarılar", $"{yeni} yeni uyarı var. Görmek için tıklayın.");
        }
        catch (Exception ex)
        {
            // Veritabanına ulaşılamasa da program açılsın; ekranlar kendi hatasını gösterir.
            lblDurum.Caption = "Uyarılar kontrol edilemedi: " + ex.Message;
            return;
        }

        if (!uyariServisi.YapayZekaHazir)
            return;

        try
        {
            lblDurum.Caption = "Yapay zeka uyarıları yorumluyor...";
            int yorumlanan = await uyariServisi.YorumlariOlusturAsync();
            lblDurum.Caption = yorumlanan > 0 ? $"{yorumlanan} uyarıya yapay zeka yorumu eklendi." : "Hazır";
            (MdiChildren.OfType<UyariListeForm>().FirstOrDefault())?.ListeyiYenile();
        }
        catch (Exception ex)
        {
            // Yapay zeka hatası programı etkilemesin; sadece durum çubuğunda görünür.
            lblDurum.Caption = "Yapay zeka yorumu alınamadı: " + ex.Message;
        }

        await HaftalikRaporuKontrolEt();
    }

    /// <summary>Son genel rapordan bu yana 7 gün geçtiyse yeni haftalık rapor üretilir ve bildirilir.</summary>
    private async Task HaftalikRaporuKontrolEt()
    {
        try
        {
            var raporServisi = new AIRaporServisi();
            if (!raporServisi.GenelRaporGerekli())
                return;

            lblDurum.Caption = "Yapay zeka haftalık raporu hazırlıyor...";
            await raporServisi.GenelRaporOlusturAsync();
            lblDurum.Caption = "Haftalık yapay zeka raporu hazır.";
            (MdiChildren.OfType<AIRaporlariForm>().FirstOrDefault())?.ListeyiYenile();
            _bildirim.Show(this, RaporBildirimiBasligi, "Yapay zekanın sürü raporu hazır. Görmek için tıklayın.");
        }
        catch (Exception ex)
        {
            lblDurum.Caption = "Haftalık rapor hazırlanamadı: " + ex.Message;
        }
    }

    private const string RaporBildirimiBasligi = "Haftalık rapor hazır";

    /// <summary>Bildirime tıklanınca ilgili ekran açılır: rapor bildirimi raporları, diğerleri uyarıları.</summary>
    private void Bildirim_AlertClick(object? sender, AlertClickEventArgs e)
    {
        if (e.Info.Caption == RaporBildirimiBasligi)
            FormAc<AIRaporlariForm>();
        else
            UyarilariAc();
    }

    /// <summary>Ribbon'daki Uyarılar butonunda okunmamış uyarı sayısını gösterir.</summary>
    private void UyariSayisiniGuncelle()
    {
        try
        {
            int okunmamis = new UyariServisi().OkunmamisSayisi();
            btnUyarilar.Caption = okunmamis > 0 ? $"Uyarılar ({okunmamis})" : "Uyarılar";
        }
        catch
        {
            btnUyarilar.Caption = "Uyarılar";
        }
    }

    private void UyarilariAc()
    {
        bool ilkKez = !MdiChildren.OfType<UyariListeForm>().Any();
        FormAc<UyariListeForm>();
        if (ilkKez)
            MdiChildren.OfType<UyariListeForm>().Single().UyarilarDegisti += (_, _) => UyariSayisiniGuncelle();
    }

    /// <summary>Butonlara DevExpress'in hazır SVG ikon kütüphanesinden (DevExpress.Images) ikon atar.</summary>
    private void IkonlariYukle()
    {
        IkonAta(btnHayvanlar, "business objects/bo_contact");
        IkonAta(btnGruplar, "business objects/bo_department");
        IkonAta(btnPadoklar, "icon builder/travel_mappointer");
        IkonAta(btnHayvanTurleri, "business objects/bo_category");

        IkonAta(btnTartimlar, "chart/chart");
        IkonAta(btnYemlemeler, "business objects/bo_order");
        IkonAta(btnLaktasyonlar, "scheduling/timelineview");
        IkonAta(btnSutKayitlari, "chart/charttype_splinearea");
        IkonAta(btnYemler, "business objects/bo_product");
        IkonAta(btnRasyonlar, "business objects/bo_order_item");
        IkonAta(btnBesiPerformansi, "business objects/bo_kpi_scorecard");

        IkonAta(btnSaglikKayitlari, "business objects/bo_attention");
        IkonAta(btnAsiKayitlari, "scheduling/calendar");
        IkonAta(btnTohumlamalar, "scheduling/monthview");

        IkonAta(btnAsistan, "icon builder/actions_comment");
        IkonAta(btnUyarilar, "icon builder/actions_bell");
        IkonAta(btnRaporlar, "business objects/bo_resume");
    }

    private static void IkonAta(BarButtonItem buton, string yol)
    {
        // Kütüphanedeki anahtar biçimi: "svgimages/business%20objects/bo_contact.svg"
        string anahtar = $"svgimages/{yol.Replace(" ", "%20")}.svg";
        buton.ImageOptions.SvgImage = ImageResourceCache.Default.GetSvgImage(anahtar);
    }

    /// <summary>
    /// Generic yardımcı metot: T türündeki formu ana formun içinde sekme olarak açar.
    /// Form zaten açıksa ikinci kopyasını açmaz, mevcut sekmeyi öne getirir.
    /// "where T : Form, new()" kısıtı: T bir Form olmalı ve parametresiz kurucusu bulunmalı.
    /// Kullanım: FormAc&lt;HayvanListeForm&gt;();
    /// </summary>
    private void FormAc<T>() where T : Form, new()
    {
        Form? acikForm = MdiChildren.FirstOrDefault(f => f is T);
        if (acikForm is not null)
        {
            acikForm.Activate();
            return;
        }

        var form = new T { MdiParent = this };
        form.Show();
    }

    /// <summary>
    /// Ribbon'daki herhangi bir butona tıklanınca çalışır: butonun ekranı _ekranlar sözlüğünden bulunur.
    /// Henüz yapılmamış ekranlar için bilgi mesajı gösterilir.
    /// </summary>
    private void Ribbon_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.Item is not BarButtonItem)
            return;

        lblDurum.Caption = e.Item.Caption;

        if (_ekranlar.TryGetValue(e.Item, out Action? ekraniAc))
        {
            ekraniAc();
            return;
        }

        XtraMessageBox.Show(this,
            $"\"{e.Item.Caption}\" ekranı henüz hazırlanmadı.",
            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
