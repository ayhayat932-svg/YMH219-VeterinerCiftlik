using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta;
using Anthropic.Models.Beta.Messages;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Anthropic'in Claude modelini resmi C# kütüphanesiyle (Anthropic NuGet paketi) kullanır.
/// Kütüphane arka planda HttpClient ile Claude API'ye istek atar; hata türlerini ve yeniden denemeyi hazır verir.
/// </summary>
public class ClaudeYapayZekaServisi : IYapayZekaServisi
{
    public const string VarsayilanModel = "claude-opus-5-5";

    private readonly AnthropicClient _istemci;
    private readonly string _model;

    public ClaudeYapayZekaServisi(string apiAnahtari, string? model = null)
    {
        _istemci = new AnthropicClient { ApiKey = apiAnahtari };
        _model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model;
    }

    public string Ad => $"Claude ({_model})";

    public bool Hazir => true;

    public async Task<string> SorAsync(string sistemTalimati, IReadOnlyList<KonusmaMesaji> konusma, CancellationToken iptal = default)
    {
        var mesajlar = konusma
            .Select(m => m.VeterinerMi
                ? (BetaMessageParam)new BetaUserMessageParam { Content = m.Metin }
                : new BetaAssistantMessageParam { Content = m.Metin })
            .ToList();

        var istek = new MessageCreateParams
        {
            Model = _model,
            MaxTokens = 16000,
            System = sistemTalimati,
            Messages = mesajlar,
            // Model bir isteği güvenlik nedeniyle reddederse, aynı çağrıda uygun bir yedek modelle cevaplanır.
            Betas = [AnthropicBeta.ServerSideFallback2026_07_01],
            Fallbacks = new Default(),
        };

        BetaMessage cevap;
        try
        {
            cevap = await _istemci.Beta.Messages.Create(istek, cancellationToken: iptal);
        }
        catch (AnthropicUnauthorizedException ex)
        {
            throw new IsKuraliException("Yapay zeka API anahtarı geçersiz. appsettings.json içindeki anahtarı kontrol edin.", ex);
        }
        catch (AnthropicRateLimitException ex)
        {
            throw new IsKuraliException("Yapay zekaya çok sık istek gönderildi. Biraz bekleyip tekrar deneyin.", ex);
        }
        catch (Anthropic5xxException ex)
        {
            throw new IsKuraliException("Yapay zeka servisi şu an yanıt vermiyor. Biraz sonra tekrar deneyin.", ex);
        }
        catch (AnthropicIOException ex)
        {
            throw new IsKuraliException("Yapay zeka servisine bağlanılamadı. İnternet bağlantısını kontrol edin.", ex);
        }
        catch (AnthropicApiException ex)
        {
            throw new IsKuraliException($"Yapay zeka isteği reddedildi: {ex.Message}", ex);
        }

        if (cevap.StopReason == "refusal")
            throw new IsKuraliException("Yapay zeka bu soruyu yanıtlamayı reddetti. Soruyu farklı ifade etmeyi deneyin.");

        string metin = string.Join("\n", cevap.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(t => t.Text)).Trim();
        if (metin.Length == 0)
            throw new IsKuraliException("Yapay zeka boş bir cevap döndürdü.");

        if (cevap.StopReason == "max_tokens")
            metin += "\n\n(Cevap uzunluk sınırına ulaştığı için kesildi.)";

        return metin;
    }
}
