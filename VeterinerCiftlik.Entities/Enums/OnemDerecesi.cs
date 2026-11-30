using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

/// <summary>Sayısal değerler sıralı olduğu için "OnemDerecesi >= Yuksek" gibi karşılaştırma yapılabilir.</summary>
public enum OnemDerecesi
{
    [Display(Name = "Düşük")] Dusuk = 1,
    [Display(Name = "Orta")] Orta = 2,
    [Display(Name = "Yüksek")] Yuksek = 3,
    [Display(Name = "Kritik")] Kritik = 4
}
