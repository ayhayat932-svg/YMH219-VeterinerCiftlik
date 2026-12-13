using System.Text.Json;
using System.Text.Json.Nodes;

namespace VeterinerCiftlik.Business;

/// <summary>
/// Yapay zekadan JSON istenen durumlarda cevabı güvenle okur.
/// Modeller JSON'u bazen ```json ... ``` bloğu içinde ya da önüne açıklama ekleyerek yazar;
/// ilk '{' ile son '}' arası alınır.
/// </summary>
internal static class YapayZekaJson
{
    public static JsonNode Oku(string cevap)
    {
        int bas = cevap.IndexOf('{');
        int son = cevap.LastIndexOf('}');
        if (bas < 0 || son <= bas)
            throw new IsKuraliException("Yapay zeka beklenen biçimde (JSON) cevap vermedi. Tekrar deneyin.");

        try
        {
            return JsonNode.Parse(cevap[bas..(son + 1)])
                ?? throw new IsKuraliException("Yapay zeka boş bir JSON döndürdü.");
        }
        catch (JsonException ex)
        {
            throw new IsKuraliException("Yapay zekanın cevabı okunamadı (bozuk JSON). Tekrar deneyin.", ex);
        }
    }
}
