using System.ComponentModel.DataAnnotations;

namespace VeterinerCiftlik.Entities.Enums;

// Enum'lar veritabanında sayı (int) olarak saklanır.
// [Display(Name)] ise ekranda (DevExpress Grid, ComboBox) Türkçe karakterli görünecek adı verir.
// Yeni değer eklemek migration gerektirmez; mevcut sayılar değiştirilmemelidir.
public enum HayvanKategorisi
{
    [Display(Name = "Büyükbaş")] Buyukbas = 1,
    [Display(Name = "Küçükbaş")] Kucukbas = 2,

    /// <summary>Tavuk, hindi, ördek gibi kümes hayvanları.</summary>
    [Display(Name = "Kanatlı")] Kanatli = 3,

    /// <summary>At, eşek gibi tek tırnaklılar.</summary>
    [Display(Name = "Tek Tırnaklı")] TekTirnakli = 4
}
