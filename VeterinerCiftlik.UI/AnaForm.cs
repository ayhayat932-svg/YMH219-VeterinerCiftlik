using DevExpress.XtraBars;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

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
            [btnAnaSayfa] = AnaSayfayiAc,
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
            [btnAsiProgrami] = FormAc<AsiProgramiListeForm>,
            [btnAsiHatirlatmalari] = AsiHatirlatmalariniAc,
            [btnVeterinerGirisi] = VeterinerGirisiVeyaKilit,
            [btnSifreDegistir] = VeterinerSifresiniDegistir,
            [btnUyarilar] = UyarilariAc,
            [btnAsistan] = FormAc<AsistanForm>,
            [btnRaporlar] = FormAc<AIRaporlariForm>
        };
        tabbedMdiManager.SelectedPageChanged += (_, _) =>
        {
            (ActiveMdiChild as ListeFormTemel)?.SekmeyeDonuldu();
            (ActiveMdiChild as AnaSayfaForm)?.Yenile();
            (ActiveMdiChild as UyariListeForm)?.ListeyiYenile();
            (ActiveMdiChild as AIRaporlariForm)?.ListeyiYenile();
            (ActiveMdiChild as AsiHatirlatmalariForm)?.ListeyiYenile();
        };
        IkonlariYukle();
        // Sade (tek satır) şeritte butonların yanında adları da görünsün; yoksa sadece simge kalıyor.
        foreach (BarItem buton in _ekranlar.Keys)
            buton.RibbonStyle = RibbonItemStyles.Large | RibbonItemStyles.SmallWithText;
        IconOptions.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); // exe'nin simgesi (uygulama.ico)

        // Hangi ekran hangi şerit sekmesinde: açık ekran değişince şerit de o ekranın sekmesine geçer.
        _ekranSayfalari = new Dictionary<Type, RibbonPage>
        {
            [typeof(AnaSayfaForm)] = pageKayitlar,
            [typeof(HayvanListeForm)] = pageKayitlar, [typeof(GrupListeForm)] = pageKayitlar,
            [typeof(PadokListeForm)] = pageKayitlar, [typeof(HayvanTuruListeForm)] = pageKayitlar,
            [typeof(TartimListeForm)] = pageBesi, [typeof(YemlemeListeForm)] = pageBesi, [typeof(YemListeForm)] = pageBesi,
            [typeof(RasyonListeForm)] = pageBesi, [typeof(BesiPerformansForm)] = pageBesi,
            [typeof(LaktasyonListeForm)] = pageSut, [typeof(SutKaydiListeForm)] = pageSut,
            [typeof(SaglikKaydiListeForm)] = pageSaglik, [typeof(AsiKaydiListeForm)] = pageSaglik,
            [typeof(TohumlamaListeForm)] = pageSaglik, [typeof(AsiProgramiListeForm)] = pageSaglik,
            [typeof(AsiHatirlatmalariForm)] = pageSaglik,
            [typeof(AsistanForm)] = pageYapayZeka, [typeof(UyariListeForm)] = pageYapayZeka, [typeof(AIRaporlariForm)] = pageYapayZeka
        };
        tabbedMdiManager.SelectedPageChanged += (_, _) =>
        {
            if (ActiveMdiChild is Form acik && _ekranSayfalari.TryGetValue(acik.GetType(), out RibbonPage? sayfa))
                ribbon.SelectedPage = sayfa;
        };
        Resize += (_, _) => SeridiEkranaUydur();
        lblTarih.Caption = DateTime.Today.ToString("dd MMMM yyyy, dddd");

        _bildirim = new AlertControl(components) { AutoFormDelay = 8000 };
        _bildirim.AlertClick += Bildirim_AlertClick;

        // Uygulama açık kaldıkça aşı hatırlatmaları saatte bir yeniden kontrol edilir (gün değişince yeni aşılar girer).
        _asiZamanlayici = new System.Windows.Forms.Timer(components!) { Interval = (int)TimeSpan.FromHours(1).TotalMilliseconds };
        _asiZamanlayici.Tick += async (_, _) => await AsiHatirlatmalariniKontrolEt();

        VeterinerYetkisi.Degisti += (_, _) => VeterinerDurumunuGoster();
        VeterinerDurumunuGoster();
    }

    private readonly Dictionary<Type, RibbonPage> _ekranSayfalari;

    /// <summary>
    /// Küçük ekranda (ör. 1366×768 dizüstü ya da %150 ölçek) büyük şerit tablonun yerini kaplamasın diye
    /// şerit tek satırlık sade görünüme geçer; pencere büyüyünce klasik görünüme döner.
    /// Yükseklik ekran ölçeğinden bağımsız (96 DPI cinsinden) karşılaştırılır.
    /// </summary>
    private void SeridiEkranaUydur()
    {
        if (WindowState == FormWindowState.Minimized)
            return;
        int mantiksalYukseklik = ClientSize.Height * 96 / DeviceDpi;
        CommandLayout istenen = mantiksalYukseklik < KucukEkranYuksekligi ? CommandLayout.Simplified : CommandLayout.Classic;
        if (ribbon.CommandLayout != istenen)
            ribbon.CommandLayout = istenen;
    }

    private const int KucukEkranYuksekligi = 760;

    // ---- Veteriner kilidi ----

    /// <summary>Kilitliyse kilit ekranını açar, veteriner modundaysa kilitler.</summary>
    private void VeterinerGirisiVeyaKilit()
    {
        if (VeterinerYetkisi.VeterinerMi)
            VeterinerYetkisi.Kilitle();
        else
            VeterinerGirisForm.GirisIste(this);
    }

    /// <summary>Her zaman kullanılabilir: mevcut şifreyi bilmeyen değiştiremez. Şifre hiç yoksa ilk şifre belirlenir.</summary>
    private void VeterinerSifresiniDegistir()
    {
        if (!VeterinerYetkisi.SifreBelirlendi())
        {
            VeterinerGirisForm.GirisIste(this);
            return;
        }
        using var form = new VeterinerGirisForm(VeterinerGirisForm.Mod.Degistir);
        if (form.ShowDialog(this) == DialogResult.OK)
            lblDurum.Caption = "Veteriner şifresi değiştirildi.";
    }

    /// <summary>Şeritteki buton ve durum çubuğu kilit durumunu gösterir.</summary>
    private void VeterinerDurumunuGoster()
    {
        bool veteriner = VeterinerYetkisi.VeterinerMi;
        btnVeterinerGirisi.Caption = veteriner ? "Kilitle" : "Veteriner Girişi";
        IkonAta(btnVeterinerGirisi, veteriner ? "icon builder/security_unlock" : "icon builder/security_lock");
        lblDurum.Caption = veteriner
            ? "Veteriner modu: sağlık verileri değiştirilebilir."
            : "Sağlık verileri kilitli (çiftçi sadece görüntüler).";
    }

    private readonly System.Windows.Forms.Timer _asiZamanlayici;
    private bool _asiKontrolEdiliyor;

    /// <summary>
    /// Pencere ekrana geldikten sonra açılış işleri yapılır (açılış beklemesin diye OnShown'da):
    /// önce uyarı kuralları, sonra arka planda yapay zeka işleri. Yapay zeka cevabı beklenirken program kullanılabilir.
    /// </summary>
    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        SeridiEkranaUydur();
        AnaSayfayiAc();
        var uyariServisi = new UyariServisi();
        try
        {
            int yeni = uyariServisi.KurallariCalistir();
            UyariSayisiniGuncelle();
            if (yeni > 0)
                MdiChildren.OfType<AnaSayfaForm>().FirstOrDefault()?.Yenile(); // Az önce üretilen uyarılar da görünsün.
            if (yeni > 0)
                _bildirim.Show(this, "Yeni uyarılar", $"{yeni} yeni uyarı var. Görmek için tıklayın.");
        }
        catch (Exception ex)
        {
            // Veritabanına ulaşılamasa da program açılsın; ekranlar kendi hatasını gösterir.
            lblDurum.Caption = "Uyarılar kontrol edilemedi: " + ex.Message;
            return;
        }

        await AsiHatirlatmalariniKontrolEt();
        _asiZamanlayici.Start();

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

    /// <summary>
    /// Aşı programına göre 3 gün içindeki aşılar için yapay zekaya çiftçi ve veteriner bildirimi yazdırır,
    /// e-postayla gönderir ve sağ altta bildirim gösterir. Açılışta ve saatte bir çalışır.
    /// </summary>
    private async Task AsiHatirlatmalariniKontrolEt()
    {
        if (_asiKontrolEdiliyor)
            return; // Önceki kontrol (yapay zeka cevabı) hâlâ sürüyor.
        _asiKontrolEdiliyor = true;
        try
        {
            AsiHatirlatmasi? yeni = await new AsiHatirlatmaServisi().KontrolEtAsync();
            AsiHatirlatmaSayisiniGuncelle();
            if (yeni is null)
                return;

            (MdiChildren.OfType<AsiHatirlatmalariForm>().FirstOrDefault())?.ListeyiYenile(yeni.Id);
            string ozet = yeni.Kalemler.Count == 1 ? "1 hayvanın aşısı yaklaşıyor." : $"{yeni.Kalemler.Count} aşı yaklaşıyor.";
            _bildirim.Show(this, AsiBildirimiBasligi, $"{ozet} Çiftçi ve veteriner için bildirim hazır. Görmek için tıklayın.");
        }
        catch (Exception ex)
        {
            lblDurum.Caption = "Aşı hatırlatmaları kontrol edilemedi: " + ex.Message;
        }
        finally
        {
            _asiKontrolEdiliyor = false;
        }
    }

    private const string AsiBildirimiBasligi = "Aşı hatırlatması";

    private void AsiHatirlatmaSayisiniGuncelle()
    {
        try
        {
            int okunmamis = new AsiHatirlatmaServisi().OkunmamisSayisi();
            btnAsiHatirlatmalari.Caption = okunmamis > 0 ? $"Aşı Hatırlatmaları ({okunmamis})" : "Aşı Hatırlatmaları";
        }
        catch
        {
            btnAsiHatirlatmalari.Caption = "Aşı Hatırlatmaları";
        }
    }

    private void AsiHatirlatmalariniAc()
    {
        bool ilkKez = !MdiChildren.OfType<AsiHatirlatmalariForm>().Any();
        FormAc<AsiHatirlatmalariForm>();
        if (ilkKez)
            MdiChildren.OfType<AsiHatirlatmalariForm>().Single().HatirlatmalarDegisti += (_, _) => AsiHatirlatmaSayisiniGuncelle();
    }

    private const string RaporBildirimiBasligi = "Haftalık rapor hazır";

    /// <summary>Bildirime tıklanınca ilgili ekran açılır: rapor bildirimi raporları, aşı bildirimi hatırlatmaları, diğerleri uyarıları.</summary>
    private void Bildirim_AlertClick(object? sender, AlertClickEventArgs e)
    {
        if (e.Info.Caption == RaporBildirimiBasligi)
            FormAc<AIRaporlariForm>();
        else if (e.Info.Caption == AsiBildirimiBasligi)
            AsiHatirlatmalariniAc();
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

    // ---- Ana sayfa ----

    private void AnaSayfayiAc()
    {
        bool ilkKez = !MdiChildren.OfType<AnaSayfaForm>().Any();
        FormAc<AnaSayfaForm>();
        if (!ilkKez)
            return;

        AnaSayfaForm sayfa = MdiChildren.OfType<AnaSayfaForm>().Single();
        sayfa.UyariSecildi += (_, uyari) => UyarininKaydiniAc(uyari);
        sayfa.EkranIstendi += (_, hedef) =>
        {
            switch (hedef)
            {
                case AnaSayfaHedefi.Hayvanlar: FormAc<HayvanListeForm>(); break;
                case AnaSayfaHedefi.SutKayitlari: FormAc<SutKaydiListeForm>(); break;
                case AnaSayfaHedefi.Uyarilar: UyarilariAc(); break;
                case AnaSayfaHedefi.AsiHatirlatmalari: AsiHatirlatmalariniAc(); break;
            }
        };
    }

    /// <summary>Uyarının nedenini gösteren ekranı açar: süt düşüşünde o hayvanın sütü, kilo uyarılarında tartımları.</summary>
    private void UyarininKaydiniAc(Uyari uyari)
    {
        switch (uyari)
        {
            case { Tur: UyariTuru.SutDusus, Hayvan: Hayvan hayvan }:
                HayvaninEkraniniAc<SutKaydiListeForm>(hayvan);
                break;
            case { Tur: UyariTuru.KiloKaybi or UyariTuru.DusukVerim, Hayvan: Hayvan hayvan }:
                HayvaninEkraniniAc<TartimListeForm>(hayvan);
                break;
            case { Tur: UyariTuru.YemlemeEksik }:
                FormAc<YemlemeListeForm>();
                break;
            default:
                UyarilariAc();
                break;
        }
    }

    private void HayvaninEkraniniAc<T>(Hayvan hayvan) where T : HayvanSecimliListeFormTemel, new()
    {
        FormAc<T>();
        MdiChildren.OfType<T>().Single().HayvaniGoster(hayvan);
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
        IkonAta(btnAnaSayfa, "icon builder/actions_home");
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
        IkonAta(btnAsiProgrami, "scheduling/recurrence");
        IkonAta(btnAsiHatirlatmalari, "scheduling/reminder");
        IkonAta(btnSifreDegistir, "icon builder/security_key");

        IkonAta(btnAsistan, "icon builder/actions_comment");
        IkonAta(btnUyarilar, "icon builder/actions_bell");
        IkonAta(btnRaporlar, "business objects/bo_resume");
    }

    private static void IkonAta(BarButtonItem buton, string yol) => buton.ImageOptions.SvgImage = Gorunum.Ikon(yol);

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
