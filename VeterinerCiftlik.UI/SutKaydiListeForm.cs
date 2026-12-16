using DevExpress.Data;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class SutKaydiListeForm : ListeFormTemel
{
    private readonly SutKaydiServisi _servis = new();

    public SutKaydiListeForm()
    {
        Text = "Süt Kayıtları";
        TarihSutunuEkle("Tarih", "Tarih");
        SutunEkle("Hayvan.KupeNo", "Hayvan / Sürü");
        SutunEkle("SabahLt", "Sabah", "{0:n2} lt");
        SutunEkle("AksamLt", "Akşam", "{0:n2} lt");
        SutunEkle("ToplamLt", "Günlük Toplam", "{0:n2} lt")
            .Summary.Add(SummaryItemType.Sum, "ToplamLt", "Toplam: {0:n2} lt");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new SutKaydiDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
