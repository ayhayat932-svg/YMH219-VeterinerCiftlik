using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

public enum TohumlamaYontemi
{
    [Display(Name = "Suni Tohumlama")] Suni = 1,
    [Display(Name = "Doğal Aşım")] Dogal = 2
}