using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tohumlamalar: sadece Büyükbaş; küpe no seçilince altta o ineğin tohumlamaları listelenir
/// (akış <see cref="HayvanSecimliListeFormTemel"/>'de). Gebe olanlarda beklenen doğum tarihi görünür.
/// </summary>
public class TohumlamaListeForm : HayvanSecimliListeFormTemel
{
    private readonly TohumlamaServisi _servis = new();

    public TohumlamaListeForm() : base(TohumlamaServisi.TohumlananKategoriler, sadeceDisiler: true)
    {
        Text = "Tohumlamalar";
        TarihSutunuEkle("Tarih", "Tohumlama Tarihi");
        EnumSutunuEkle<TohumlamaYontemi>("Yontem", "Yöntem");
        SutunEkle("BogaSperma", "Boğa / Sperma");
        SutunEkle("Tohumlayan", "Tohumlayan");

        // Kontrol yapılmadıysa boş hücre yerine "Yapılmadı" yazsın.
        var kontrolEditor = new RepositoryItemDateEdit { NullText = "Yapılmadı" };
        kontrolEditor.DisplayFormat.FormatType = FormatType.DateTime;
        kontrolEditor.DisplayFormat.FormatString = "dd.MM.yyyy";
        Grid.GridControl.RepositoryItems.Add(kontrolEditor);
        SutunEkle("GebelikKontrolTarihi", "Gebelik Kontrolü").ColumnEdit = kontrolEditor;

        SutunEkle("Durum", "Gebelik Durumu");
        TarihSutunuEkle("BeklenenDogum", "Beklenen Doğum");
    }

    protected override string KayitlarAdi => "Tohumlamaları";

    protected override IReadOnlyList<BaseEntity> HayvaninKayitlari(int hayvanId) => _servis.HayvanaGoreListele(hayvanId);

    protected override DuzenlemeFormTemel HayvanFormuOlustur(int? kayitId, int? hayvanId) =>
        new TohumlamaDuzenleForm(kayitId, hayvanId);

    /// <summary>Sağlık verisi: çiftçi görüntüler, değişiklik veteriner şifresiyle.</summary>
    protected override bool VeterinerKilitli => true;

    protected override void KaydiSil(int id) => _servis.Sil(id);

    /// <summary>Gebe yeşil, gebe değil kırmızı, kontrol bekleyen turuncu.</summary>
    protected override Color? HucreRengi(BaseEntity kayit, string alan) =>
        alan != "Durum" || kayit is not Tohumlama tohumlama ? null : tohumlama.GebelikSonucu switch
        {
            GebelikSonucu.Gebe => Gorunum.Iyi,
            GebelikSonucu.GebeDegil => Gorunum.Kotu,
            _ => Gorunum.Dikkat
        };
}
