using DevExpress.LookAndFeel;
using DevExpress.XtraEditors.Controls;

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

        // DevExpress teması (skin): tüm DevExpress kontrollerinin görünümünü tek yerden belirler.
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        Localizer.Active = new TurkceLocalizer();

        Application.Run(new AnaForm());
    }
}
