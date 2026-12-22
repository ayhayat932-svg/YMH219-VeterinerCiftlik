using DevExpress.XtraEditors;
using VeterinerCiftlik.Business;

namespace VeterinerCiftlik.UI;

/// <summary>Tüm ekranların kullandığı ortak mesaj kutuları.</summary>
public static class Mesajlar
{
    public static void Hata(IWin32Window? sahip, Exception hata)
    {
        // İş kuralı ihlali kullanıcının düzeltebileceği bir durumdur: uyarı olarak göster.
        if (hata is IsKuraliException)
        {
            XtraMessageBox.Show(sahip, hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Diğerleri (veritabanına bağlanamama gibi) teknik hatadır.
        XtraMessageBox.Show(sahip, TeknikHataMetni(hata, "İşlem tamamlanamadı."), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Kullanıcıya gösterilecek Türkçe açıklama. Veritabanına (SQL Server LocalDB) ulaşılamıyorsa
    /// ne yapılacağını söyler; diğer hatalarda kısa ayrıntıyı ekler.
    /// </summary>
    public static string TeknikHataMetni(Exception hata, string baslik)
    {
        if (VeritabaniHatasiMi(hata))
            return $"{baslik}\n\nVeritabanına bağlanılamadı. Bu bilgisayarda SQL Server LocalDB kurulu ve çalışır durumda olmalıdır " +
                   "(Visual Studio ile ya da Microsoft'un \"SQL Server Express LocalDB\" kurulumuyla gelir).\n\n" +
                   $"Ayrıntı: {EnIcHata(hata).Message}";
        return $"{baslik}\n\nAyrıntı: {EnIcHata(hata).Message}";
    }

    /// <summary>Hata zincirinde SQL Server bağlantı hatası var mı? (Arayüz SqlClient'a bağımlı olmasın diye tür adına bakılır.)</summary>
    public static bool VeritabaniHatasiMi(Exception? hata)
    {
        for (; hata is not null; hata = hata.InnerException)
            if (hata.GetType().FullName is "Microsoft.Data.SqlClient.SqlException" or "System.ComponentModel.Win32Exception")
                return true;
        return false;
    }

    private static Exception EnIcHata(Exception hata)
    {
        while (hata.InnerException is not null)
            hata = hata.InnerException;
        return hata;
    }

    /// <summary>Evet/Hayır sorusu. Yanlışlıkla Enter'a basılmasına karşı varsayılan buton Hayır'dır.</summary>
    public static bool Onayla(IWin32Window sahip, string soru) =>
        XtraMessageBox.Show(sahip, soru, "Onay", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}