using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

public class HayvanTuruListeForm : ListeFormTemel
{
    private readonly HayvanTuruServisi _servis = new();

    public HayvanTuruListeForm()
    {
        Text = "Hayvan Türleri";
        SutunEkle("Ad", "Tür Adı");
        EnumSutunuEkle<HayvanKategorisi>("Kategori", "Kategori");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new HayvanTuruDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
