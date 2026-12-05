using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public class GrupListeForm : ListeFormTemel
{
    private readonly GrupServisi _servis = new();

    public GrupListeForm()
    {
        Text = "Gruplar";
        SutunEkle("Ad", "Grup Adı");
        SutunEkle("HayvanTuru.Ad", "Tür");
        EnumSutunuEkle<GrupAmaci>("Amac", "Amaç");
        SutunEkle("Padok.Ad", "Padok");
        SutunEkle("Rasyon.Ad", "Rasyon");
        SutunEkle("HayvanSayisi", "Hayvan Sayısı");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new GrupDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
