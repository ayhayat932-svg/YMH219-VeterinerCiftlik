using System.IO;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraSplashScreen;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.UI;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Beklenmeyen bir hata programı İngilizce .NET penceresiyle kapatmasın: Türkçe mesaj gösterilir, kayıt dosyasına yazılır.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => BeklenmeyenHata(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => BeklenmeyenHata((Exception)e.ExceptionObject);

        // DevExpress teması (skin): tüm DevExpress kontrollerinin görünümünü tek yerden belirler.
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        Localizer.Active = new TurkceLocalizer();

        if (!VeritabaniniHazirla())
            return;

        Application.Run(new AnaForm());
    }

    /// <summary>
    /// Veritabanı yoksa oluşturulur, eski sürümdeyse güncellenir (EF Core migration).
    /// Bu sırada açılış ekranı gösterilir. Veritabanına ulaşılamazsa program açılmaz.
    /// </summary>
    private static bool VeritabaniniHazirla()
    {
        SplashScreenManager.ShowSkinSplashScreen(
            logoImage: Icon.ExtractAssociatedIcon(Application.ExecutablePath)?.ToBitmap(),
            title: "Veteriner Çiftlik Yönetim Sistemi",
            subtitle: "Besi, süt ve sağlık takibi",
            footer: "YMH219 Nesne Yönelimli Programlama",
            loading: "Veritabanı hazırlanıyor...");
        try
        {
            VeritabaniServisi.Hazirla();
            return true;
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseForm(false);
            HatayiKaydet(ex);
            XtraMessageBox.Show(Mesajlar.TeknikHataMetni(ex, "Veritabanı hazırlanamadığı için program açılamadı."),
                "Veteriner Çiftlik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        finally
        {
            SplashScreenManager.CloseForm(false);
        }
    }

    private static void BeklenmeyenHata(Exception hata)
    {
        HatayiKaydet(hata);
        if (hata is IsKuraliException)
        {
            Mesajlar.Hata(null, hata);
            return;
        }
        XtraMessageBox.Show(
            Mesajlar.TeknikHataMetni(hata, "Beklenmeyen bir hata oluştu; program çalışmaya devam ediyor.") +
            $"\n\nAyrıntılar şu dosyaya kaydedildi:\n{HataKayitDosyasi}",
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Hata ayrıntısı (yığın izi dahil) kullanıcının yerel klasöründeki hatalar.log dosyasına eklenir.</summary>
    private static readonly string HataKayitDosyasi = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VeterinerCiftlik", "hatalar.log");

    private static void HatayiKaydet(Exception hata)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(HataKayitDosyasi)!);
            File.AppendAllText(HataKayitDosyasi, $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {hata}\n\n");
        }
        catch
        {
            // Kayıt yazılamasa da mesaj gösterilir.
        }
    }
}