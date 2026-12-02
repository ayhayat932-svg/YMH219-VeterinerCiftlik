using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class PadokListeForm : ListeFormTemel
{
    private readonly PadokServisi _servis = new();

    public PadokListeForm()
    {
        Text = "Padoklar";
        SutunEkle("Ad", "Padok Adı");
        SutunEkle("Kapasite", "Kapasite");
        SutunEkle("HayvanSayisi", "İçindeki Hayvan");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new PadokDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
