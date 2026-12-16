using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class SaglikKaydiListeForm : ListeFormTemel
{
    private readonly SaglikKaydiServisi _servis = new();

    public SaglikKaydiListeForm()
    {
        Text = "Sağlık Kayıtları";
        TarihSutunuEkle("Tarih", "Tarih");
        SutunEkle("Hayvan.KupeNo", "Hayvan / Sürü");
        SutunEkle("Belirti", "Belirti");
        SutunEkle("Teshis", "Teşhis");
        SutunEkle("Tedavi", "Tedavi");
        SutunEkle("Not", "Not");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new SaglikKaydiDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
