using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

public enum Cinsiyet
{
    [Display(Name = "Erkek")] Erkek = 1,
    [Display(Name = "Dişi")] Disi = 2
}
