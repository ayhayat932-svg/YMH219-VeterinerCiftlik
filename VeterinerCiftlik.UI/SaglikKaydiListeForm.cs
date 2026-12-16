using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Sağlık kayıtları: kategori → küpe no / kümes / ad seçilir, altta o hayvanın sağlık kayıtları listelenir
/// (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Tüm kategoriler; Grup sütunu olay anındaki grubu gösterir.
/// </summary>
public class SaglikKaydiListeForm : HayvanSecimliListeFormTemel
{
    private readonly SaglikKaydiServisi _servis = new();

    public SaglikKaydiListeForm() : base(kategoriler: null)
    {
        Text = "Sağlık Kayıtları";
        TarihSutunuEkle("Tarih", "Tarih");
        SutunEkle("Grup.Ad", "Grup");
        SutunEkle("Teshis", "Teşhis");
        SutunEkle("Tedavi", "Tedavi");
        SutunEkle("Not", "Not");
    }

    protected override string KayitlarAdi => "Sağlık kayıtlarını";

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new SaglikKaydiDuzenleForm(kayitId, hayvanId);

    /// <summary>Sağlık verisi: çiftçi görüntüler, değişiklik veteriner şifresiyle.</summary>
    protected override bool VeterinerKilitli => true;

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
