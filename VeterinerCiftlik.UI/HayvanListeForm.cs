using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public class HayvanListeForm : ListeFormTemel
{
    private readonly HayvanServisi _servis = new();

    public HayvanListeForm()
    {
        Text = "Hayvanlar";
        SutunEkle("KupeNo", "Küpe No");
        SutunEkle("HayvanTuru.Ad", "Tür");
        SutunEkle("Irk", "Irk");
        EnumSutunuEkle<Cinsiyet>("Cinsiyet", "Cinsiyet");
        TarihSutunuEkle("DogumTarihi", "Doğum Tarihi");
        SutunEkle("YasAy", "Yaş (Ay)");
        TarihSutunuEkle("GirisTarihi", "Giriş Tarihi");
        SutunEkle("GirisKilosu", "Giriş Kilosu", "{0:n2} kg");
        SutunEkle("Grup.Ad", "Grup");
        SutunEkle("Anne.KupeNo", "Anne Küpe No");
        EnumSutunuEkle<HayvanDurumu>("Durum", "Durum");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new HayvanDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
