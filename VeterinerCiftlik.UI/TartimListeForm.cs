using DevExpress.Data;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class TartimListeForm : ListeFormTemel
{
    private readonly TartimServisi _servis = new();

    public TartimListeForm()
    {
        Text = "Tartımlar";
        TarihSutunuEkle("Tarih", "Tarih");
        SutunEkle("Hayvan.KupeNo", "Hayvan / Sürü");
        SutunEkle("Kilo", "Canlı Ağırlık", "{0:n2} kg");
        SutunEkle("OncekiKilo", "Önceki Ağırlık", "{0:n2} kg");
        SutunEkle("GunlukArtis", "Günlük Artış", "{0:n3} kg/gün")
            .Summary.Add(SummaryItemType.Average, "GunlukArtis", "Ort: {0:n3} kg/gün");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new TartimDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
