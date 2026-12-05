using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class RasyonListeForm : ListeFormTemel
{
    private readonly RasyonServisi _servis = new();

    public RasyonListeForm()
    {
        Text = "Rasyonlar";
        SutunEkle("Ad", "Rasyon Adı");
        SutunEkle("Aciklama", "Açıklama");
        SutunEkle("HayvanBasiGunlukKg", "Günlük Yem / Hayvan", "{0:n2} kg");
        SutunEkle("HayvanBasiGunlukMaliyet", "Günlük Maliyet / Hayvan", "{0:n2} TL");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new RasyonDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
