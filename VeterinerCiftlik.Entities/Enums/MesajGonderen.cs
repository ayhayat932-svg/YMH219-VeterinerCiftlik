using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

public enum MesajGonderen
{
    [Display(Name = "Veteriner")] Veteriner = 1,
    [Display(Name = "Asistan")] Asistan = 2
}
