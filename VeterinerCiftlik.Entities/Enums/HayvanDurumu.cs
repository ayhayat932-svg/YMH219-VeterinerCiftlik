using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

/// <summary>
/// Hayvan satılınca ya da ölünce kaydı silinmez, durumu değişir.
/// Böylece geçmiş tartım, sağlık ve yem verileri raporlarda kullanılmaya devam eder.
/// </summary>
public enum HayvanDurumu
{
    [Display(Name = "Aktif")] Aktif = 1,
    [Display(Name = "Satıldı")] Satildi = 2,
    [Display(Name = "Öldü")] Oldu = 3
}
