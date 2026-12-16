using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using VeterinerCiftlik.DataAccess;

namespace VeterinerCiftlik.Business;

/// <summary>E-posta gönderme sözleşmesi; program SMTP ayrıntısını bilmez (testte sahtesi kullanılabilir).</summary>
public interface IEpostaGonderici
{
    /// <summary>Gönderici ve en az bir alıcı tanımlı mı?</summary>
    bool Ayarli { get; }

    string? CiftciAdresi { get; }
    string? VeterinerAdresi { get; }

    /// <summary>Hata durumunda kullanıcıya gösterilebilecek mesajla IsKuraliException fırlatır.</summary>
    Task GonderAsync(string alici, string konu, string metin, CancellationToken iptal = default);
}

/// <summary>appsettings.json'daki "Eposta" bölümü. Şifre sadece bu dosyada durur, repoya girmez.</summary>
public record EpostaAyarlari
{
    public string? SmtpSunucu { get; init; }
    public int Port { get; init; } = 587;
    public bool SslKullan { get; init; } = true;
    public string? Kullanici { get; init; }
    public string? Sifre { get; init; }
    public string? GonderenAdres { get; init; }
    public string GonderenAdi { get; init; } = "Veteriner Çiftlik";
    public string? CiftciAdresi { get; init; }
    public string? VeterinerAdresi { get; init; }

    /// <summary>Doluysa e-postalar gönderilmez, bu klasöre .eml dosyası olarak yazılır (internetsiz deneme için).</summary>
    public string? PickupKlasoru { get; init; }
}

/// <summary>SMTP ile gönderir (Gmail, Outlook vb.; Gmail'de "uygulama şifresi" kullanılır).</summary>
public class SmtpEpostaGonderici(EpostaAyarlari ayar) : IEpostaGonderici
{
    public bool Ayarli =>
        (!string.IsNullOrWhiteSpace(ayar.SmtpSunucu) || !string.IsNullOrWhiteSpace(ayar.PickupKlasoru))
        && !string.IsNullOrWhiteSpace(ayar.GonderenAdres)
        && (CiftciAdresi is not null || VeterinerAdresi is not null);

    public string? CiftciAdresi => Bosluksuz(ayar.CiftciAdresi);
    public string? VeterinerAdresi => Bosluksuz(ayar.VeterinerAdresi);

    public async Task GonderAsync(string alici, string konu, string metin, CancellationToken iptal = default)
    {
        try
        {
            using var mesaj = new MailMessage(new MailAddress(ayar.GonderenAdres!.Trim(), ayar.GonderenAdi), new MailAddress(alici))
            {
                Subject = konu,
                Body = metin,
                IsBodyHtml = false
            };

            using var istemci = new SmtpClient();
            if (!string.IsNullOrWhiteSpace(ayar.PickupKlasoru))
            {
                Directory.CreateDirectory(ayar.PickupKlasoru);
                istemci.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                istemci.PickupDirectoryLocation = ayar.PickupKlasoru;
            }
            else
            {
                istemci.Host = ayar.SmtpSunucu!.Trim();
                istemci.Port = ayar.Port;
                istemci.EnableSsl = ayar.SslKullan;
                if (!string.IsNullOrWhiteSpace(ayar.Kullanici))
                    istemci.Credentials = new NetworkCredential(ayar.Kullanici.Trim(), ayar.Sifre);
            }

            await istemci.SendMailAsync(mesaj, iptal);
        }
        catch (FormatException ex)
        {
            throw new IsKuraliException($"E-posta adresi geçersiz ({alici}). appsettings.json içindeki \"Eposta\" ayarlarını kontrol edin.", ex);
        }
        catch (SmtpException ex)
        {
            throw new IsKuraliException($"E-posta gönderilemedi ({alici}): {ex.Message}", ex);
        }
    }

    private static string? Bosluksuz(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

/// <summary>Ayar yoksa kullanılır: hiçbir şey göndermez (bildirimler yine uygulamada görünür).</summary>
public class EpostaKapali : IEpostaGonderici
{
    public bool Ayarli => false;
    public string? CiftciAdresi => null;
    public string? VeterinerAdresi => null;

    public Task GonderAsync(string alici, string konu, string metin, CancellationToken iptal = default) =>
        throw new IsKuraliException("E-posta ayarlı değil.");
}

/// <summary>Ayar dosyasına göre e-posta göndericisini oluşturur (Factory deseni, yapay zeka fabrikası gibi).</summary>
public static class EpostaFabrikasi
{
    public static IEpostaGonderici Olustur()
    {
        IConfigurationSection s;
        try
        {
            s = BaglantiAyarlari.Ayarlar.GetSection("Eposta");
        }
        catch (FileNotFoundException)
        {
            return new EpostaKapali();
        }

        if (!s.Exists())
            return new EpostaKapali();

        return new SmtpEpostaGonderici(new EpostaAyarlari
        {
            SmtpSunucu = s["SmtpSunucu"],
            Port = int.TryParse(s["Port"], out int port) ? port : 587,
            SslKullan = !bool.TryParse(s["SslKullan"], out bool ssl) || ssl,
            Kullanici = s["Kullanici"],
            Sifre = s["Sifre"],
            GonderenAdres = s["GonderenAdres"],
            GonderenAdi = string.IsNullOrWhiteSpace(s["GonderenAdi"]) ? "Veteriner Çiftlik" : s["GonderenAdi"]!,
            CiftciAdresi = s["CiftciAdresi"],
            VeterinerAdresi = s["VeterinerAdresi"],
            PickupKlasoru = s["PickupKlasoru"]
        });
    }
}