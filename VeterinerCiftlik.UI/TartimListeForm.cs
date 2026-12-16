using DevExpress.Data;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tartımlar: kategori → küpe no / kümes / ad seçilir, altta o hayvanın tartımları listelenir
/// (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Tüm kategoriler tartılabilir.
/// </summary>
public class TartimListeForm : HayvanSecimliListeFormTemel
{
    private readonly TartimServisi _servis = new();
    private readonly GridColumn _colKilo, _colOncekiKilo;

    public TartimListeForm() : base(kategoriler: null)
    {
        Text = "Tartımlar";
        TarihSutunuEkle("Tarih", "Tarih");
        _colKilo = SutunEkle("Kilo", "Canlı Ağırlık", "{0:n2} kg");
        _colOncekiKilo = SutunEkle("OncekiKilo", "Önceki Ağırlık", "{0:n2} kg");
        SutunEkle("GunlukArtis", "Günlük Artış", "{0:n3} kg/gün")
            .Summary.Add(SummaryItemType.Average, "GunlukArtis", "Ort: {0:n3} kg/gün");
    }

    protected override string KayitlarAdi => "Tartımları";

    /// <summary>Kanatlı sürüde tek tek tartılmaz, hayvan başı ortalama girilir.</summary>
    protected override void KategoriyeGoreDuzenle(HayvanKategorisi? kategori)
    {
        bool suru = kategori?.SuruOlarakTutulurMu() == true;
        _colKilo.Caption = suru ? "Ort. Ağırlık (hayvan başı)" : "Canlı Ağırlık";
        _colOncekiKilo.Caption = suru ? "Önceki Ort. Ağırlık" : "Önceki Ağırlık";
    }

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new TartimDuzenleForm(kayitId, hayvanId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
