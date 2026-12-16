using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

/// <summary>Gebelik kontrolünün sonucu. Kontrol yapılmadıysa tohumlama kaydında boş (null) kalır.</summary>
public enum GebelikSonucu
{
    [Display(Name = "Gebe")] Gebe = 1,
    [Display(Name = "Gebe Değil")] GebeDegil = 2
}