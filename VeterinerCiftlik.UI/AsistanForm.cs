using System.Text;
using DevExpress.XtraEditors;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Veteriner asistanı sohbet ekranı. Soru gönderilince çiftliğin güncel verileri soruyla birlikte
/// yapay zekaya gider; istek sürerken ekran donmaz (async/await).
/// </summary>
public partial class AsistanForm : XtraForm
{
    private readonly AsistanServisi _servis = new();
    private bool _mesgul;

    public AsistanForm()
    {
        InitializeComponent();
        Gorunum.IkonVer(btnTemizle, "icon builder/actions_trash");
        Gorunum.OneCikar(btnGonder, "icon builder/actions_send");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        lblSaglayici.Text = _servis.Hazir
            ? $"Yapay zeka: {_servis.SaglayiciAdi}. Sorularınız çiftliğin güncel verileriyle birlikte gönderilir."
            : "Yapay zeka kapalı: API anahtarı tanımlı değil. Anahtarı VeterinerCiftlik.UI\\appsettings.json dosyasındaki " +
              "\"YapayZeka\" bölümüne yazıp programı yeniden başlatın (README > Yapay zeka kurulumu).";
        GecmisiGoster();
        DurumuGuncelle();
    }

    // ---- Görünüm ----

    private void GecmisiGoster(string? bekleyenSoru = null)
    {
        try
        {
            var metin = new StringBuilder();
            foreach (SohbetMesaji m in _servis.Gecmis())
                MesajYaz(metin, m.Gonderen == MesajGonderen.Veteriner, m.Tarih, m.Mesaj);

            if (bekleyenSoru is not null)
            {
                MesajYaz(metin, true, DateTime.Now, bekleyenSoru);
                metin.AppendLine("Asistan düşünüyor...");
            }

            if (metin.Length == 0)
                metin.Append("Örnek sorular:\r\n- Bu hafta kilo alımı en düşük hayvanlar hangileri, olası nedenleri neler?\r\n" +
                             "- TR-1001'in son tartımlarını değerlendirir misin?\r\n- Son bir ayda hangi hayvanlar hastalandı?");

            memGecmis.Text = metin.ToString();
            memGecmis.SelectionStart = memGecmis.Text.Length; // En alta kaydır.
            memGecmis.ScrollToCaret();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private static void MesajYaz(StringBuilder metin, bool veterinerMi, DateTime zaman, string mesaj)
    {
        metin.AppendLine($"{(veterinerMi ? "Veteriner" : "Asistan")}  ({zaman:dd.MM.yyyy HH:mm})");
        metin.AppendLine(mesaj.Replace("\r\n", "\n").Replace("\n", "\r\n"));
        metin.AppendLine();
    }

    private void DurumuGuncelle()
    {
        btnGonder.Enabled = _servis.Hazir && !_mesgul;
        memSoru.Enabled = !_mesgul;
        btnTemizle.Enabled = !_mesgul;
        btnGonder.Text = _mesgul ? "Bekleniyor..." : "Gönder";
    }

    // ---- Olaylar ----

    private async void BtnGonder_Click(object sender, EventArgs e)
    {
        string soru = memSoru.Text.Trim();
        if (soru.Length == 0 || _mesgul)
            return;

        _mesgul = true;
        DurumuGuncelle();
        GecmisiGoster(soru);

        try
        {
            await _servis.SorAsync(soru);
            if (IsDisposed)
                return; // Cevap gelene kadar sekme kapatıldıysa.
            memSoru.Text = "";
            GecmisiGoster();
        }
        catch (Exception ex)
        {
            if (IsDisposed)
                return;
            GecmisiGoster(); // Soru kayda geçmedi; kutuda kalır, tekrar gönderilebilir.
            Mesajlar.Hata(this, ex);
        }
        finally
        {
            if (!IsDisposed)
            {
                _mesgul = false;
                DurumuGuncelle();
                memSoru.Focus();
            }
        }
    }

    /// <summary>Ctrl+Enter ile gönder (Enter tek başına yeni satır açar).</summary>
    private void MemSoru_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BtnGonder_Click(sender, e);
        }
    }

    private void BtnTemizle_Click(object sender, EventArgs e)
    {
        if (!Mesajlar.Onayla(this, "Tüm sohbet geçmişi silinsin mi?"))
            return;

        try
        {
            _servis.GecmisiTemizle();
            GecmisiGoster();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }
}
