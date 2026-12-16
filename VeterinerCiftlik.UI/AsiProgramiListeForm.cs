using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Aşı programı: her hayvan türü için düzenli yapılan aşılar ve tekrar aralıkları.
/// Yapay zeka bu programa göre yaklaşan aşıları 3 gün önceden çiftçiye ve veterinere bildirir.
/// </summary>
public class AsiProgramiListeForm : ListeFormTemel
{
    private readonly AsiProgramiServisi _servis = new();

    public AsiProgramiListeForm()
    {
        Text = "Aşı Programı";
        SutunEkle("HayvanTuru.Ad", "Hayvan Türü");
        EnumSutunuEkle<HayvanKategorisi>("HayvanTuru.Kategori", "Kategori");
        SutunEkle("AsiAdi", "Aşı");
        SutunEkle("TekrarGun", "Kaç Günde Bir");
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() => _servis.Listele();

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) => new AsiProgramiDuzenleForm(kayitId);

    /// <summary>Sağlık verisi: çiftçi görüntüler, değişiklik veteriner şifresiyle.</summary>
    protected override bool VeterinerKilitli => true;

    protected override void KaydiSil(int id) => _servis.Sil(id);
}