using DevExpress.XtraEditors;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Kilit ekranı: sağlık verilerini değiştirmek için veteriner şifresi istenir.
/// Şifre hiç belirlenmemişse ilk kez belirlenir; veteriner modundayken şifre değiştirilebilir.
/// </summary>
public class VeterinerGirisForm : XtraForm
{
    public enum Mod { Giris, IlkSifre, Degistir }

    private readonly Mod _mod;
    private readonly TextEdit _txtSifre = SifreKutusu(), _txtTekrar = SifreKutusu();
    private readonly LabelControl _lblHata = new() { AutoSizeMode = LabelAutoSizeMode.Vertical, Width = 360 };

    /// <summary>
    /// Veteriner modunda değilse kilit ekranını açar. Veteriner modundaysa (ya da giriş başarılı olursa) true döner.
    /// </summary>
    public static bool GirisIste(IWin32Window sahip)
    {
        if (VeterinerYetkisi.VeterinerMi)
            return true;
        using var form = new VeterinerGirisForm(VeterinerYetkisi.SifreBelirlendi() ? Mod.Giris : Mod.IlkSifre);
        return form.ShowDialog(sahip) == DialogResult.OK && VeterinerYetkisi.VeterinerMi;
    }

    public VeterinerGirisForm() : this(Mod.Giris) { }

    public VeterinerGirisForm(Mod mod)
    {
        _mod = mod;
        Text = mod switch
        {
            Mod.IlkSifre => "Veteriner Şifresi Belirle",
            Mod.Degistir => "Veteriner Şifresini Değiştir",
            _ => "Veteriner Girişi"
        };
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(400, mod == Mod.Giris ? 210 : 260);
        Padding = new Padding(20);

        var aciklama = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = 360,
            Text = mod switch
            {
                Mod.IlkSifre => "Sağlık verilerini sadece veteriner hekim değiştirebilir; çiftçi görüntüler.\n" +
                                $"İlk kullanım: veteriner şifresini belirleyin (en az {VeterinerYetkisi.EnAzUzunluk} karakter).",
                Mod.Degistir => $"Yeni veteriner şifresini girin (en az {VeterinerYetkisi.EnAzUzunluk} karakter).",
                _ => "Sağlık verileri kilitli: çiftçi sadece görüntüleyebilir.\nDeğişiklik için veteriner şifresini girin."
            }
        };
        _lblHata.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical;

        var tamam = new SimpleButton { Text = mod == Mod.Giris ? "Giriş" : "Kaydet", Size = new Size(110, 32) };
        var iptal = new SimpleButton { Text = "İptal", Size = new Size(110, 32), DialogResult = DialogResult.Cancel };
        tamam.Click += (_, _) => Onayla();
        AcceptButton = tamam;
        CancelButton = iptal;

        // Dikey yerleşim
        int y = 20;
        Yerlestir(aciklama, ref y, 12);
        Yerlestir(new LabelControl { Text = mod == Mod.Giris ? "Şifre:" : "Yeni şifre:" }, ref y, 4);
        Yerlestir(_txtSifre, ref y, 10);
        if (mod != Mod.Giris)
        {
            Yerlestir(new LabelControl { Text = "Yeni şifre (tekrar):" }, ref y, 4);
            Yerlestir(_txtTekrar, ref y, 10);
        }
        Yerlestir(_lblHata, ref y, 8);
        iptal.Location = new Point(ClientSize.Width - 20 - iptal.Width, ClientSize.Height - 20 - iptal.Height);
        tamam.Location = new Point(iptal.Left - 10 - tamam.Width, iptal.Top);
        Controls.AddRange([tamam, iptal]);
        ActiveControl = _txtSifre;
    }

    private void Onayla()
    {
        try
        {
            if (_mod == Mod.Giris)
                VeterinerYetkisi.GirisYap(_txtSifre.Text);
            else
                VeterinerYetkisi.SifreBelirle(_txtSifre.Text, _txtTekrar.Text);
            DialogResult = DialogResult.OK;
        }
        catch (IsKuraliException ex)
        {
            _lblHata.Text = ex.Message;
            _txtSifre.SelectAll();
            _txtSifre.Focus();
        }
    }

    private void Yerlestir(Control c, ref int y, int bosluk)
    {
        c.Location = new Point(20, y);
        if (c is TextEdit)
            c.Width = 360;
        Controls.Add(c);
        y += c.Height + bosluk;
    }

    private static TextEdit SifreKutusu()
    {
        var t = new TextEdit();
        t.Properties.UseSystemPasswordChar = true; // Yazılan şifre noktalarla görünür.
        t.Properties.MaxLength = 100;
        return t;
    }
}
