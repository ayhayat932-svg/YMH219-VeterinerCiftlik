using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public class YemListeForm : ListeFormTemel
{
    private readonly YemServisi _servis = new();

    public YemListeForm()
    {
        Text = "Yemler";
        SutunEkle("Ad", "Yem Adı");
        EnumSutunuEkle<YemTuru>("Tur", "Tür");
        SutunEkle("HayvanTuruAdi", "Hayvan Türü");
        SutunEkle("BirimFiyat", "Kg Fiyatı", "{0:n2} TL");
        SutunEkle("Stok", "Stok", "{0:n2} kg");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new YemDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
