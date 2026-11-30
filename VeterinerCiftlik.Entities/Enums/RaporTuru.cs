using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

public enum RaporTuru
{
    /// <summary>Tüm sürünün periyodik özeti.</summary>
    [Display(Name = "Genel")] Genel = 1,

    /// <summary>Tek bir hayvana ait değerlendirme.</summary>
    [Display(Name = "Hayvan")] Hayvan = 2
}
