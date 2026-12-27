using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Veteriner Çiftlik Yönetim Sistemi Kaldırma")]

/// <summary>
/// Programı kaldırır. Sadece kurulumun yazdığı listedeki dosyaları siler; veritabanına dokunmaz.
/// </summary>
static class Kaldir
{
    const string Ad = "Veteriner Çiftlik Yönetim Sistemi";

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        string kendisi = Assembly.GetExecutingAssembly().Location;
        string klasor = Path.GetDirectoryName(kendisi);
        string liste = Path.Combine(klasor, "kurulum-dosyalari.txt");
        if (!File.Exists(liste))
        {
            MessageBox.Show("Kurulum listesi bulunamadı, program kaldırılamadı.", Ad, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (MessageBox.Show("Program ve ayar dosyası (appsettings.json) kaldırılsın mı?\n\nVeritabanındaki kayıtlarınız silinmez.", Ad,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            KaldirDosyalari(klasor, kendisi, liste);
        }
        catch (Exception hata)
        {
            MessageBox.Show("Kaldırma tamamlanamadı:\n" + hata.Message + "\n\nProgram açıksa kapatıp tekrar deneyin.", Ad, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        MessageBox.Show("Program kaldırıldı.", Ad, MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Çalışan exe kendini silemez: birkaç saniye sonra komut satırı siler, klasör boşsa onu da kaldırır.
        Process.Start(new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & del \"" + kendisi + "\" & rd \"" + klasor + "\"")
            { CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
    }

    static void KaldirDosyalari(string klasor, string kendisi, string liste)
    {
        // Program açıksa exe silinemez ve hiçbir şey eksilmeden burada durulur.
        string[] yollar = File.ReadAllLines(liste).Where(s => s != "").Select(s => Path.Combine(klasor, s)).ToArray();
        string exe = Path.Combine(klasor, "VeterinerCiftlik.UI.exe");
        if (File.Exists(exe))
            File.Delete(exe);
        foreach (string yol in yollar.Where(y => !y.Equals(kendisi, StringComparison.OrdinalIgnoreCase) && File.Exists(y)))
            File.Delete(yol);
        File.Delete(liste);
        foreach (string alt in Directory.GetDirectories(klasor).Where(d => !Directory.EnumerateFileSystemEntries(d).Any()))
            Directory.Delete(alt);
        Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\VeterinerCiftlik", false);
    }
}
