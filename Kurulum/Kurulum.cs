using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Veteriner Çiftlik Yönetim Sistemi Kurulumu")]
[assembly: AssemblyProduct("Veteriner Çiftlik Yönetim Sistemi")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace VeterinerCiftlik.Kurulum
{
    /// <summary>
    /// Kurulum sihirbazı (Setup.exe). Program dosyaları exe'nin içine zip olarak gömülüdür.
    /// .NET Framework ile derlenir: Windows 10/11'de hazır geldiği için sihirbazın kendisi ek kurulum istemez.
    /// Sadece bu kullanıcı için kurar, yönetici izni gerekmez.
    /// </summary>
    static class Giris
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new KurulumForm());
        }
    }

    /// <summary>Kurulumun kendisi; pencereden bağımsızdır.</summary>
    static class Kurucu
    {
        public const string ProgramAdi = "Veteriner Çiftlik Yönetim Sistemi";
        public const string ExeAdi = "VeterinerCiftlik.UI.exe";
        public const string KaldiriciAdi = "Kaldir.exe";
        public const string ListeAdi = "kurulum-dosyalari.txt";
        const string AyarDosyasi = "appsettings.json";

        public static string VarsayilanKlasor
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\VeterinerCiftlik"); }
        }

        /// <summary>Bilgisayardaki en yeni LocalDB sürümü; yoksa null.</summary>
        public static string LocalDbSurumu()
        {
            using (RegistryKey kok = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (RegistryKey k = kok.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions"))
                return k == null ? null : k.GetSubKeyNames().OrderByDescending(s => { Version v; return Version.TryParse(s, out v) ? v : new Version(0, 0); }).FirstOrDefault();
        }

        public static void Kur(string klasor, bool masaustu, Action<int, string> ilerleme)
        {
            klasor = Path.GetFullPath(klasor).TrimEnd('\\');
            Directory.CreateDirectory(klasor);
            var yazilan = new List<string>();

            using (Stream paket = Assembly.GetExecutingAssembly().GetManifestResourceStream("paket.zip"))
            using (var zip = new ZipArchive(paket, ZipArchiveMode.Read))
            {
                List<ZipArchiveEntry> dosyalar = zip.Entries.Where(g => g.Name != "").ToList();
                for (int i = 0; i < dosyalar.Count; i++)
                {
                    string goreli = dosyalar[i].FullName.Replace('/', '\\');
                    string hedef = Path.GetFullPath(Path.Combine(klasor, goreli));
                    if (!hedef.StartsWith(klasor + "\\", StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Pakette geçersiz dosya yolu: " + goreli);

                    Directory.CreateDirectory(Path.GetDirectoryName(hedef));
                    // Üzerine kurulumda kullanıcının kendi ayarları (bağlantı, API anahtarı) korunur.
                    if (!(goreli == AyarDosyasi && File.Exists(hedef)))
                        dosyalar[i].ExtractToFile(hedef, true);
                    yazilan.Add(goreli);
                    ilerleme((i + 1) * 95 / dosyalar.Count, goreli);
                }
            }

            ilerleme(97, "Kısayollar oluşturuluyor");
            var kisayollar = new List<string> { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), ProgramAdi + ".lnk") };
            if (masaustu)
                kisayollar.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), ProgramAdi + ".lnk"));
            foreach (string yol in kisayollar)
                KisayolYap(yol, Path.Combine(klasor, ExeAdi), klasor);

            // Kaldırıcı sadece bu listedeki dosyaları siler.
            File.WriteAllLines(Path.Combine(klasor, ListeAdi), yazilan.Concat(kisayollar));
            KaldirmaKaydiYaz(klasor);
            ilerleme(100, "Tamamlandı");
        }

        static void KisayolYap(string yol, string hedef, string klasor)
        {
            Type tur = Type.GetTypeFromProgID("WScript.Shell");
            object kabuk = Activator.CreateInstance(tur);
            object k = tur.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, kabuk, new object[] { yol });
            Type kt = k.GetType();
            kt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, k, new object[] { hedef });
            kt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, k, new object[] { klasor });
            kt.InvokeMember("Save", BindingFlags.InvokeMethod, null, k, null);
        }

        /// <summary>Windows Ayarlar > Uygulamalar listesinde görünmesi için.</summary>
        static void KaldirmaKaydiYaz(string klasor)
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\VeterinerCiftlik"))
            {
                k.SetValue("DisplayName", ProgramAdi);
                k.SetValue("DisplayVersion", "1.0.0");
                k.SetValue("Publisher", "YMH219 Dönem Projesi");
                k.SetValue("DisplayIcon", Path.Combine(klasor, ExeAdi));
                k.SetValue("InstallLocation", klasor);
                k.SetValue("UninstallString", "\"" + Path.Combine(klasor, KaldiriciAdi) + "\"");
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }
    }

    /// <summary>Sihirbaz penceresi: Hoş geldiniz → Konum → Kuruluyor → Tamamlandı.</summary>
    class KurulumForm : Form
    {
        const string LocalDbAdresi = "https://learn.microsoft.com/tr-tr/sql/database-engine/configure-windows/sql-server-express-localdb";

        readonly Panel[] _sayfalar = new Panel[4];
        readonly Label _baslik = new Label(), _altBaslik = new Label(), _durum = new Label(), _sonuc = new Label();
        readonly Button _geri = new Button(), _ileri = new Button(), _iptal = new Button();
        readonly TextBox _klasor = new TextBox();
        readonly CheckBox _masaustu = new CheckBox(), _baslat = new CheckBox();
        readonly ProgressBar _cubuk = new ProgressBar();
        readonly BackgroundWorker _isci = new BackgroundWorker { WorkerReportsProgress = true };
        readonly string _localDb;
        int _sayfa;

        public KurulumForm() : this(Kurucu.LocalDbSurumu()) { }

        public KurulumForm(string localDb)
        {
            _localDb = localDb;
            Text = Kurucu.ProgramAdi + " Kurulumu";
            Font = new Font("Segoe UI", 9f);
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(600, 400);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);

            var ust = new Panel { Bounds = new Rectangle(0, 0, 600, 84), BackColor = Color.FromArgb(0, 103, 192) };
            ust.Controls.Add(new PictureBox { Image = Icon.ToBitmap(), SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(20, 18, 48, 48) });
            Yaz(ust, _baslik, 84, 16, 500, 28, new Font("Segoe UI Semibold", 13f), Color.White);
            Yaz(ust, _altBaslik, 85, 47, 500, 22, Font, Color.FromArgb(222, 236, 249));
            Controls.Add(ust);

            for (int i = 0; i < 4; i++)
                Controls.Add(_sayfalar[i] = new Panel { Bounds = new Rectangle(0, 84, 600, 256), Visible = false });
            HosGeldinizSayfasi(_sayfalar[0]);
            KonumSayfasi(_sayfalar[1]);
            Yaz(_sayfalar[2], _durum, 28, 60, 544, 24, Font, Color.Black);
            _cubuk.Bounds = new Rectangle(28, 90, 544, 22);
            _sayfalar[2].Controls.Add(_cubuk);
            Yaz(_sayfalar[3], _sonuc, 28, 24, 544, 130, Font, Color.Black);
            _baslat.Text = "Programı şimdi başlat";
            _baslat.Checked = true;
            _baslat.SetBounds(28, 170, 300, 24);
            _sayfalar[3].Controls.Add(_baslat);

            var alt = new Panel { Bounds = new Rectangle(0, 340, 600, 60), BackColor = Color.FromArgb(243, 243, 243) };
            Dugme(alt, _geri, "< Geri", 290, () => Goster(_sayfa - 1));
            Dugme(alt, _ileri, "İleri >", 390, Ilerle);
            Dugme(alt, _iptal, "İptal", 490, Close);
            Controls.Add(alt);
            AcceptButton = _ileri;

            _isci.DoWork += (s, e) => { var a = (object[])e.Argument; Kurucu.Kur((string)a[0], (bool)a[1], (y, d) => _isci.ReportProgress(y, d)); };
            _isci.ProgressChanged += (s, e) => { _cubuk.Value = e.ProgressPercentage; _durum.Text = (string)e.UserState; };
            _isci.RunWorkerCompleted += (s, e) => Bitti(e.Error);
            FormClosing += (s, e) => e.Cancel = _isci.IsBusy; // Dosyalar yarım kalmasın.
            Goster(0);
        }

        void HosGeldinizSayfasi(Panel p)
        {
            Yaz(p, new Label { Text = "Bu sihirbaz programı bilgisayarınıza kurar. Yönetici izni gerekmez.\n\nGereksinimler:" }, 28, 20, 544, 64, Font, Color.Black);
            Yaz(p, new Label { Text = "✔  Windows 10 / 11 (64 bit)" }, 40, 86, 530, 24, Font, Color.FromArgb(16, 124, 16));
            Yaz(p, new Label { Text = "✔  .NET 10: kurmanız gerekmez, paketin içinde" }, 40, 112, 530, 24, Font, Color.FromArgb(16, 124, 16));
            bool var_ = _localDb != null;
            Yaz(p, new Label { Text = var_ ? "✔  SQL Server LocalDB " + _localDb + " bulundu" : "✖  SQL Server LocalDB bulunamadı. Program veritabanı için LocalDB kullanır." },
                40, 138, 530, 24, Font, var_ ? Color.FromArgb(16, 124, 16) : Color.FromArgb(196, 43, 28));
            if (var_)
                return;
            var bag = new LinkLabel { Text = "LocalDB'yi Microsoft'un sayfasından indirin", Bounds = new Rectangle(60, 164, 500, 22) };
            bag.LinkClicked += (s, e) => Process.Start(LocalDbAdresi);
            p.Controls.Add(bag);
            Yaz(p, new Label { Text = "Kuruluma devam edebilirsiniz; LocalDB'yi sonra da kurabilirsiniz." }, 60, 188, 510, 24, Font, Color.DimGray);
        }

        void KonumSayfasi(Panel p)
        {
            Yaz(p, new Label { Text = "Program şu klasöre kurulacak:" }, 28, 28, 544, 22, Font, Color.Black);
            _klasor.Text = Kurucu.VarsayilanKlasor;
            _klasor.SetBounds(28, 54, 444, 24);
            p.Controls.Add(_klasor);
            var gozat = new Button();
            Dugme(p, gozat, "Gözat...", 482, () =>
            {
                using (var d = new FolderBrowserDialog { Description = "Kurulum klasörünün oluşturulacağı yeri seçin" })
                    if (d.ShowDialog(this) == DialogResult.OK)
                        _klasor.Text = Path.Combine(d.SelectedPath, "VeterinerCiftlik");
            });
            gozat.Top = 52;
            Yaz(p, new Label { Text = "Yaklaşık 400 MB boş alan gerekir." }, 28, 84, 544, 22, Font, Color.DimGray);
            _masaustu.Text = "Masaüstüne kısayol ekle";
            _masaustu.Checked = true;
            _masaustu.SetBounds(28, 124, 400, 24);
            p.Controls.Add(_masaustu);
        }

        void Goster(int sayfa)
        {
            _sayfa = sayfa;
            for (int i = 0; i < 4; i++)
                _sayfalar[i].Visible = i == sayfa;
            _baslik.Text = new[] { "Kuruluma hoş geldiniz", "Kurulum yeri", "Kuruluyor", "Kurulum tamamlandı" }[sayfa];
            _altBaslik.Text = new[] { Kurucu.ProgramAdi, "Klasörü ve kısayolları seçin", "Dosyalar kopyalanıyor, lütfen bekleyin", Kurucu.ProgramAdi }[sayfa];
            _geri.Visible = sayfa == 1;
            _iptal.Visible = sayfa < 2;
            _ileri.Visible = sayfa != 2;
            _ileri.Text = new[] { "İleri >", "Kur", "", "Bitir" }[sayfa];
            Refresh(); // Sayfa hemen çizilsin.
        }

        void Ilerle()
        {
            if (_sayfa == 0)
                Goster(1);
            else if (_sayfa == 1)
            {
                if (!Path.IsPathRooted(_klasor.Text.Trim()))
                {
                    MessageBox.Show(this, "Geçerli bir klasör seçin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _klasor.Text = _klasor.Text.Trim();
                Goster(2);
                _isci.RunWorkerAsync(new object[] { _klasor.Text, _masaustu.Checked });
            }
            else
            {
                if (_baslat.Checked && _baslat.Visible)
                    Process.Start(new ProcessStartInfo(Path.Combine(_klasor.Text, Kurucu.ExeAdi)) { WorkingDirectory = _klasor.Text });
                Close();
            }
        }

        void Bitti(Exception hata)
        {
            if (hata != null)
            {
                MessageBox.Show(this, "Kurulum tamamlanamadı:\n" + hata.Message + "\n\nProgram açıksa kapatıp tekrar deneyin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Goster(1);
                return;
            }
            _sonuc.Text = "Program kuruldu:\n" + _klasor.Text + "\n\nBaşlat menüsünde \"" + Kurucu.ProgramAdi + "\" adıyla bulabilirsiniz.\n" +
                          "Veritabanı ilk açılışta kendiliğinden, boş olarak oluşturulur.";
            Goster(3);
        }

        static void Yaz(Control sahip, Label l, int x, int y, int en, int boy, Font f, Color renk)
        {
            l.SetBounds(x, y, en, boy);
            l.Font = f;
            l.ForeColor = renk;
            sahip.Controls.Add(l);
        }

        static void Dugme(Control sahip, Button b, string metin, int x, Action is_)
        {
            b.Text = metin;
            b.SetBounds(x, 15, 90, 28);
            b.Click += (s, e) => is_();
            sahip.Controls.Add(b);
        }
    }
}
