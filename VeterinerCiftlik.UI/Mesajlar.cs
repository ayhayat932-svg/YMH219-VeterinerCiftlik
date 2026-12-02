using DevExpress.XtraEditors;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.UI;

/// <summary>Tüm ekranların kullandığı ortak mesaj kutuları.</summary>
public static class Mesajlar
{
    public static void Hata(IWin32Window sahip, Exception hata)
    {
        // İş kuralı ihlali kullanıcının düzeltebileceği bir durumdur: uyarı olarak göster.
        if (hata is IsKuraliException)
        {
            XtraMessageBox.Show(sahip, hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Diğerleri (veritabanına bağlanamama gibi) teknik hatadır.
        XtraMessageBox.Show(sahip,
            $"İşlem tamamlanamadı. Veritabanı bağlantısını kontrol edin.\n\nAyrıntı: {hata.Message}",
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Evet/Hayır sorusu. Yanlışlıkla Enter'a basılmasına karşı varsayılan buton Hayır'dır.</summary>
    public static bool Onayla(IWin32Window sahip, string soru) =>
        XtraMessageBox.Show(sahip, soru, "Onay", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
