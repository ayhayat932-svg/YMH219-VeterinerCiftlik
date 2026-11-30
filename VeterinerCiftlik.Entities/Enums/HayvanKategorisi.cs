using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

// Enum'lar veritabanında sayı (int) olarak saklanır.
// [Display(Name)] ise ekranda (DevExpress Grid, ComboBox) Türkçe karakterli görünecek adı verir.
public enum HayvanKategorisi
{
    [Display(Name = "Büyükbaş")] Buyukbas = 1,
    [Display(Name = "Küçükbaş")] Kucukbas = 2
}
