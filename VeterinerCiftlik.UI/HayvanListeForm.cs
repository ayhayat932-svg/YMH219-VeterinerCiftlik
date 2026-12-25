using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Hayvan listesi. Üstteki "Kategori" seçimiyle sadece o kategorideki kayıtlar listelenir ve
/// sütunlar kategoriye uyar (kanatlıda "Kümes / Sürü" ve "Adet", atta "Adı"...).
/// Kategori seçiliyken "Yeni" o kategoride kayıt açar.
/// </summary>
public class HayvanListeForm : ListeFormTemel
{
    private readonly HayvanServisi _servis = new();
    private readonly ImageComboBoxEdit _cmbKategori = new();
    private readonly GridColumn _colKimlik, _colAdet, _colAnne, _colGirisKilosu;

    public HayvanListeForm()
    {
        Text = "Hayvanlar";
        _colKimlik = SutunEkle("KupeNo", "Küpe No / Ad");
        SutunEkle("HayvanTuru.Ad", "Tür");
        _colAdet = SutunEkle("Adet", "Adet");
        SutunEkle("Irk", "Irk");
        EnumSutunuEkle<Cinsiyet>("Cinsiyet", "Cinsiyet");
        TarihSutunuEkle("DogumTarihi", "Doğum Tarihi");
        SutunEkle("YasAy", "Yaş (Ay)");
        TarihSutunuEkle("GirisTarihi", "Giriş Tarihi");
        _colGirisKilosu = SutunEkle("GirisKilosu", "Giriş Kilosu", "{0:n2} kg");
        SutunEkle("Grup.Ad", "Grup");
        _colAnne = SutunEkle("Anne.KupeNo", "Anne Küpe No");
        EnumSutunuEkle<HayvanDurumu>("Durum", "Durum");

        // Toplam satırında kayıt sayısının yanında hayvan sayısı da görünsün (sürüler adediyle).
        _colAdet.Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Adet", "{0} hayvan");

        _cmbKategori.Name = "cmbKategori";
        _cmbKategori.Properties.Items.AddEnum(typeof(HayvanKategorisi));
        _cmbKategori.Properties.NullText = "Tüm hayvanlar";
        _cmbKategori.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear) { ToolTip = "Filtreyi kaldır" });
        _cmbKategori.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
                _cmbKategori.EditValue = null;
        };
        _cmbKategori.EditValueChanged += (_, _) =>
        {
            SutunlariKategoriyeGoreDuzenle();
            Yenile();
        };
        UstPaneleEkle("Kategori:", _cmbKategori);
    }

    private HayvanKategorisi? SeciliKategori => _cmbKategori.EditValue as HayvanKategorisi?;

    private void SutunlariKategoriyeGoreDuzenle()
    {
        HayvanKategorisi? k = SeciliKategori;
        bool suru = k?.SuruOlarakTutulurMu() == true;

        _colKimlik.Caption = k?.KimlikEtiketi() ?? "Küpe No / Ad";
        _colGirisKilosu.Caption = suru ? "Ort. Giriş Kilosu" : "Giriş Kilosu";
        _colAdet.Visible = k is null || suru;  // Tek hayvanlarda adet hep 1.
        _colAnne.Visible = !suru;              // Sürünün annesi olmaz.
        if (_colAdet.Visible)
            _colAdet.VisibleIndex = 2;
    }

    protected override IReadOnlyList<BaseEntity> VerileriGetir() =>
        SeciliKategori is HayvanKategorisi k ? _servis.KategoriyeGoreListele(k) : _servis.Listele();

    protected override Color? HucreRengi(BaseEntity kayit, string alan) => (alan, kayit) switch
    {
        ("Durum", Hayvan { Durum: HayvanDurumu.Satildi }) => Gorunum.Dikkat,
        ("Durum", Hayvan { Durum: HayvanDurumu.Oldu }) => Gorunum.Kotu,
        _ => null
    };

    protected override DuzenlemeFormTemel DuzenlemeFormuOlustur(int? kayitId) =>
        new HayvanDuzenleForm(kayitId, kayitId is null ? SeciliKategori : null);

    protected override void KaydiSil(int id) => _servis.Sil(id);
}
