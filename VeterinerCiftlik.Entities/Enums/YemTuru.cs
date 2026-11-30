using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

public enum YemTuru
{
    /// <summary>Saman, silaj, yonca gibi lifli yemler.</summary>
    [Display(Name = "Kaba Yem")] Kaba = 1,

    /// <summary>Arpa, mısır, besi yemi gibi enerjisi yüksek yemler.</summary>
    [Display(Name = "Kesif Yem")] Kesif = 2
}
