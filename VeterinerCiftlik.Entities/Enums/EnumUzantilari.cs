using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VeterinerCiftlik.Entities.Enums;

public static class EnumUzantilari
{
    /// <summary>
    /// Enum değerinin ekranda görünen Türkçe adı: [Display(Name = "Kanatlı")] varsa o, yoksa değerin kendisi.
    /// Kullanım (extension method): HayvanKategorisi.Kanatli.GorunenAd() → "Kanatlı"
    /// </summary>
    public static string GorunenAd(this Enum deger) =>
        deger.GetType().GetField(deger.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? deger.ToString();
}
