namespace VeterinerCiftlik.Entities;

/// <summary>Rasyonun bir satırı: "bu yemden hayvan başına günde X kg".</summary>
public class RasyonDetay : BaseEntity
{
    private decimal _hayvanBasiGunlukKg;

    public int RasyonId { get; set; }
    public Rasyon Rasyon { get; set; } = null!;

    public int YemId { get; set; }
    public Yem Yem { get; set; } = null!;

    public decimal HayvanBasiGunlukKg
    {
        get => _hayvanBasiGunlukKg;
        set => _hayvanBasiGunlukKg = PozitifSayi(value, "Hayvan başı günlük miktar");
    }
}
