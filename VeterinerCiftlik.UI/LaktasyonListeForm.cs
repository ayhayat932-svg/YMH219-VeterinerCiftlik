using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Laktasyonlar: büyükbaş / küçükbaş seçilir, küpe no seçilince altta o hayvanın laktasyonları listelenir
/// (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Günlük verim, o laktasyonun süt kayıtlarının ortalamasıdır.
/// </summary>
public class LaktasyonListeForm : HayvanSecimliListeFormTemel
{
    private readonly LaktasyonServisi _servis = new();

    public LaktasyonListeForm() : base(SutKaydiServisi.SutVerenKategoriler, sadeceDisiler: true)
    {
        Text = "Laktasyonlar";
        SutunEkle("No", "Kaçıncı Laktasyon", "{0}. laktasyon");
        TarihSutunuEkle("Baslangic", "Laktasyon Başlangıcı");

        // Bitişi boş olan laktasyon sürüyor demektir; boş hücre yerine "Devam ediyor" yazsın.
        var bitisEditor = new RepositoryItemDateEdit { NullText = "Devam ediyor" };
        bitisEditor.DisplayFormat.FormatType = FormatType.DateTime;
        bitisEditor.DisplayFormat.FormatString = "dd.MM.yyyy";
        Grid.GridControl.RepositoryItems.Add(bitisEditor);
        SutunEkle("Bitis", "Laktasyon Bitişi").ColumnEdit = bitisEditor;

        SutunEkle("KuruDonemGun", "Kuru Dönem", "{0} gün");
        SutunEkle("OrtalamaGunlukVerim", "Günlük Verim (ort.)", "{0:n2} lt");
        SutunEkle("SagimGunu", "Sağım Süresi", "{0} gün");
        SutunEkle("ToplamSut", "Toplam Süt", "{0:n2} lt")
            .Summary.Add(SummaryItemType.Sum, "ToplamSut", "Toplam: {0:n2} lt");
    }

    protected override string KayitlarAdi => "Laktasyonları";

    /// <summary>Süren laktasyon ("Devam ediyor") yeşil.</summary>
    protected override Color? HucreRengi(BaseEntity kayit, string alan) =>
        alan == "Bitis" && kayit is Laktasyon { DevamEdiyor: true } ? Gorunum.Iyi : null;

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new LaktasyonDuzenleForm(kayitId, hayvanId);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
