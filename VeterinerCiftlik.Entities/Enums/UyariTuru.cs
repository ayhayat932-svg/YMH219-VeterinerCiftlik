using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

/// <summary>
/// Uyarının hangi kural tarafından üretildiği.
/// Business katmanındaki her UyariKurali alt sınıfı bunlardan birini üretir.
/// </summary>
public enum UyariTuru
{
    [Display(Name = "Kilo Kaybı")] KiloKaybi = 1,
    [Display(Name = "Düşük Verim")] DusukVerim = 2,
    [Display(Name = "Aşı Gecikmesi")] AsiGecikmesi = 3,
    [Display(Name = "Yemleme Eksik")] YemlemeEksik = 4,
    [Display(Name = "Süt Düşüşü")] SutDusus = 5,
    [Display(Name = "Kamera")] Kamera = 6 // 2. aşama: kamera modülü
}
