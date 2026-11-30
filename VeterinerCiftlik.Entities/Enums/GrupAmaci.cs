using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

/// <summary>Grubun hangi amaçla ayrıldığı. Rasyon (yem karışımı) bu amaca göre belirlenir.</summary>
public enum GrupAmaci
{
    [Display(Name = "Besi")] Besi = 1,
    [Display(Name = "Sağmal")] Sagmal = 2,
    [Display(Name = "Gebe")] Gebe = 3,
    [Display(Name = "Kuru")] Kuru = 4,
    [Display(Name = "Yavru")] Yavru = 5
}
