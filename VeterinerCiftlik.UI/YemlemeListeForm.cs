using DevExpress.Data;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public class YemlemeListeForm : ListeFormTemel
{
    private readonly YemlemeServisi _servis = new();

    public YemlemeListeForm()
    {
        Text = "Yemleme Kayıtları";
        TarihSutunuEkle("Tarih", "Tarih");
        SutunEkle("Grup.Ad", "Grup");
        SutunEkle("Yem.Ad", "Yem");
        SutunEkle("ToplamKg", "Verilen Toplam", "{0:n2} kg")
            .Summary.Add(SummaryItemType.Sum, "ToplamKg", "Toplam: {0:n2} kg");
        SutunEkle("HayvanSayisi", "Hayvan Sayısı");
        SutunEkle("HayvanBasiKg", "Hayvan Başı", "{0:n2} kg");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new YemlemeDuzenleForm(kayitId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
