using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Google Gemini'yi HttpClient ile doğrudan REST çağrısı yaparak kullanır (Interactions API).
/// İstek ve yanıt JSON'u elle kurulur ve okunur; ClaudeYapayZekaServisi ile aynı arayüzü uygular.
/// Durumsuz kullanılır (store = false): konuşma Google'da saklanmaz, geçmişi her istekte biz göndeririz.
/// </summary>
public class GeminiYapayZekaServisi : IYapayZekaServisi
{
    public const string VarsayilanModel = "gemini-4-hydrogen";
    private const string Adres = "https://generativelanguage.googleapis.com/v1beta/interactions";

    // Gemini 4'te modelin "düşünmesi" de bu sınırdan düşer; düşük tutulursa cevaba yer kalmaz.
    private const int EnFazlaCiktiToken = 16000;

    // Varsayılan "high" seviyesinde model çiftlik verileri üzerinde uzun uzun düşünüyor ve cevap 2 dakikayı aşabiliyor.
    // "low", Google'ın sohbet gibi hızlı cevap istenen işler için önerdiği seviyedir.
    private const string DusunmeSeviyesi = "low";

    // HttpClient bir kez oluşturulup paylaşılır (her istekte yenisi açılırsa bağlantılar tükenebilir).
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(2) };

    private readonly string _apiAnahtari;
    private readonly string _model;

    public GeminiYapayZekaServisi(string apiAnahtari, string? model = null)
    {
        _apiAnahtari = apiAnahtari;
        _model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model;
    }

    public string Ad => $"Gemini ({_model})";

    public bool Hazir => true;

    public async Task<string> SorAsync(string sistemTalimati, IReadOnlyList<KonusmaMesaji> konusma, CancellationToken iptal = default)
    {
        // Konuşma "adım" (step) listesine çevrilir: veteriner = user_input, asistan = model_output.
        var adimlar = new JsonArray();
        foreach (KonusmaMesaji m in konusma)
        {
            adimlar.Add(new JsonObject
            {
                ["type"] = m.VeterinerMi ? "user_input" : "model_output",
                ["content"] = new JsonArray(new JsonObject { ["type"] = "text", ["text"] = m.Metin })
            });
        }

        var govde = new JsonObject
        {
            ["model"] = _model,
            ["system_instruction"] = sistemTalimati,
            ["store"] = false,
            ["generation_config"] = new JsonObject { ["max_output_tokens"] = EnFazlaCiktiToken, ["thinking_level"] = DusunmeSeviyesi },
            ["input"] = adimlar
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post, Adres) { Content = JsonContent.Create(govde) };
        istek.Headers.Add("x-goog-api-key", _apiAnahtari);

        HttpResponseMessage yanit;
        try
        {
            yanit = await Http.SendAsync(istek, iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new IsKuraliException("Yapay zeka servisine bağlanılamadı. İnternet bağlantısını kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new IsKuraliException("Yapay zeka zamanında cevap vermedi. Tekrar deneyin.", ex);
        }

        using (yanit)
        {
            string metin = await yanit.Content.ReadAsStringAsync(iptal);
            if (!yanit.IsSuccessStatusCode)
                throw HataCevir(yanit.StatusCode, metin);

            return CevabiOku(metin);
        }
    }

    /// <summary>Yanıttaki model_output adımlarının metnini birleştirir.</summary>
    private static string CevabiOku(string json)
    {
        JsonNode? kok = JsonNode.Parse(json);
        if (kok is JsonArray dizi)
            kok = dizi.FirstOrDefault();

        string durum = kok?["status"]?.GetValue<string>() ?? "";
        var parcalar = (kok?["steps"] as JsonArray ?? new JsonArray())
            .Where(a => a?["type"]?.GetValue<string>() == "model_output")
            .SelectMany(a => a?["content"] as JsonArray ?? new JsonArray())
            .Where(c => c?["type"]?.GetValue<string>() == "text")
            .Select(c => c?["text"]?.GetValue<string>() ?? "");
        string cevap = string.Join("", parcalar).Trim();

        if (durum == "failed")
            throw new IsKuraliException("Yapay zeka isteği işleyemedi. Soruyu farklı ifade edip tekrar deneyin.");

        if (cevap.Length == 0)
            throw new IsKuraliException(durum == "incomplete"
                ? "Yapay zeka cevabı uzunluk sınırına takıldı. Soruyu daraltıp tekrar deneyin."
                : "Yapay zeka cevap üretmedi (içerik güvenlik nedeniyle engellenmiş olabilir). Soruyu farklı ifade edin.");

        if (durum == "incomplete")
            cevap += "\n\n(Cevap uzunluk sınırına ulaştığı için kesildi.)";

        return cevap;
    }

    /// <summary>HTTP hatasını kullanıcının anlayacağı mesaja çevirir.</summary>
    private static IsKuraliException HataCevir(HttpStatusCode kod, string govde)
    {
        // Geçersiz anahtarda Gemini 400 + API_KEY_INVALID döndürüyor (belgede 401 yazsa da), ikisi de yakalanır.
        if (kod is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden || govde.Contains("API_KEY_INVALID"))
            return new IsKuraliException("Yapay zeka API anahtarı geçersiz ya da engellenmiş. appsettings.json içindeki anahtarı kontrol edin.");

        if (kod == HttpStatusCode.TooManyRequests)
            return new IsKuraliException("Yapay zeka kullanım sınırına ulaşıldı (ücretsiz katmanda dakikalık / günlük sınır var). Biraz bekleyip tekrar deneyin.");

        if ((int)kod >= 500)
            return new IsKuraliException("Yapay zeka servisi şu an yanıt vermiyor. Biraz sonra tekrar deneyin.");

        string ayrinti = HataMesaji(govde);
        return new IsKuraliException($"Yapay zeka isteği reddedildi ({(int)kod}){(ayrinti.Length > 0 ? ": " + ayrinti : ".")}");
    }

    private static string HataMesaji(string govde)
    {
        try
        {
            JsonNode? kok = JsonNode.Parse(govde);
            if (kok is JsonArray dizi)
                kok = dizi.FirstOrDefault();
            return kok?["error"]?["message"]?.GetValue<string>() ?? "";
        }
        catch (System.Text.Json.JsonException)
        {
            return "";
        }
    }
}
