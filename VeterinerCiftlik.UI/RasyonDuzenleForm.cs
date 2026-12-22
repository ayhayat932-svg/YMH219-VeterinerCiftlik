using System.ComponentModel;
using DevExpress.Data;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Rasyonun başlığı (ad, açıklama) ve satırları (hangi yemden kaç kg) aynı formda düzenlenir.
/// Satırlar formun içindeki düzenlenebilir grid'de tutulur ve rasyonla birlikte kaydedilir.
/// </summary>
public partial class RasyonDuzenleForm : DuzenlemeFormTemel
{
    private readonly RasyonServisi _servis = new();

    // BindingList: grid'e satır eklenip silindiğinde listeyi kendiliğinden günceller.
    private BindingList<RasyonDetay> _satirlar = new();

    // Maliyet sütunu için yem fiyatları: YemId -> kg fiyatı.
    private Dictionary<int, decimal> _fiyatlar = new();

    private readonly RepositoryItemLookUpEdit _yemSecici = new();
    private readonly GridColumn _colYem;
    private readonly GridColumn _colKg;
    private readonly GridColumn _colMaliyet;

    public RasyonDuzenleForm() : this(null) { }

    public RasyonDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();

        // Yem sütunu: satırda YemId tutulur, ekranda yemin adı görünür.
        _yemSecici.DisplayMember = "Ad";
        _yemSecici.ValueMember = "Id";
        _yemSecici.NullText = "Yem seçin";
        _yemSecici.Columns.Add(new LookUpColumnInfo("Ad", "Yem"));
        _yemSecici.Columns.Add(new LookUpColumnInfo("KategoriAdi", "Hayvan Kategorisi")); // Rasyon tek bir kategoriye ait olmalı.
        _yemSecici.Columns.Add(new LookUpColumnInfo("BirimFiyat", "Kg Fiyatı") { FormatString = "n2" });
        grdSatirlar.RepositoryItems.Add(_yemSecici);

        var kgEditoru = new RepositoryItemSpinEdit { MinValue = 0, MaxValue = 1000 };
        kgEditoru.MaskSettings.Set("mask", "n2");
        kgEditoru.UseMaskAsDisplayFormat = true;
        grdSatirlar.RepositoryItems.Add(kgEditoru);

        _colYem = gvSatirlar.Columns.AddVisible("YemId", "Yem");
        _colYem.ColumnEdit = _yemSecici;

        _colKg = gvSatirlar.Columns.AddVisible("HayvanBasiGunlukKg", "Kg / Hayvan / Gün");
        _colKg.ColumnEdit = kgEditoru;
        _colKg.Summary.Add(SummaryItemType.Sum, "HayvanBasiGunlukKg", "Toplam: {0:n2} kg");

        // Unbound sütun: veritabanında yok, her satır için kg × fiyat olarak hesaplanır.
        _colMaliyet = gvSatirlar.Columns.AddVisible("Maliyet", "Maliyet (TL)");
        _colMaliyet.UnboundDataType = typeof(decimal);
        _colMaliyet.OptionsColumn.AllowEdit = false;
        _colMaliyet.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        _colMaliyet.DisplayFormat.FormatString = "n2";
        _colMaliyet.Summary.Add(SummaryItemType.Sum, "Maliyet", "Toplam: {0:n2} TL");
        // Hesaplanan (unbound) sütunun toplamı satır yokken boş gelir; "Toplam: TL" yerine 0,00 yazılsın.
        gvSatirlar.CustomDrawFooterCell += (_, e) =>
        {
            if (e.Column == _colMaliyet && e.Info.Value is null)
                e.Info.DisplayText = string.Format("Toplam: {0:n2} TL", 0m);
        };

        gvSatirlar.CustomUnboundColumnData += GvSatirlar_CustomUnboundColumnData;
        gvSatirlar.ValidateRow += GvSatirlar_ValidateRow;
        gvSatirlar.InvalidRowException += (_, e) => e.ExceptionMode = ExceptionMode.NoAction;
        gvSatirlar.KeyDown += GvSatirlar_KeyDown;
    }

    protected override void FormuHazirla()
    {
        List<Yem> yemler = new YemServisi().Listele();
        _yemSecici.DataSource = yemler;
        _fiyatlar = yemler.ToDictionary(y => y.Id, y => y.BirimFiyat);

        if (KayitId is int id)
        {
            Rasyon rasyon = _servis.Getir(id);
            Text = $"Rasyon Düzenle - {rasyon.Ad}";
            txtAd.Text = rasyon.Ad;
            memAciklama.Text = rasyon.Aciklama;
            _satirlar = new BindingList<RasyonDetay>(_servis.SatirlariGetir(id));
        }
        else
        {
            Text = "Yeni Rasyon";
        }

        grdSatirlar.DataSource = _satirlar;
    }

    protected override BaseEntity FormdanOku()
    {
        var rasyon = new Rasyon { Id = KayitId ?? 0 };
        Aktar(txtAd, () => rasyon.Ad = txtAd.Text);
        Aktar(memAciklama, () => rasyon.Aciklama = memAciklama.Text);
        Aktar(grdSatirlar, () =>
        {
            // Hücrede yazılmakta olan değeri satıra işle; satır hatalıysa kaydetme.
            gvSatirlar.CloseEditor();
            if (!gvSatirlar.UpdateCurrentRow())
                throw new ArgumentException("Kırmızı işaretli satırı düzeltin ya da Esc ile vazgeçin.");

            rasyon.Detaylar = _satirlar
                .Select(s => new RasyonDetay { YemId = s.YemId, HayvanBasiGunlukKg = s.HayvanBasiGunlukKg })
                .ToList();
        });
        return rasyon;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((Rasyon)kayit);

    // ---- Grid olayları ----

    private void GvSatirlar_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
    {
        if (e.Column == _colMaliyet && e.IsGetData && e.Row is RasyonDetay satir)
            e.Value = satir.HayvanBasiGunlukKg * _fiyatlar.GetValueOrDefault(satir.YemId);
    }

    /// <summary>Satırdan çıkarken çalışır: eksik satır listeye eklenmez, hücre kırmızı işaretlenir.</summary>
    private void GvSatirlar_ValidateRow(object sender, ValidateRowEventArgs e)
    {
        if (e.Row is not RasyonDetay satir)
            return;

        if (satir.YemId == 0)
        {
            e.Valid = false;
            gvSatirlar.SetColumnError(_colYem, "Yem seçilmelidir.");
        }

        if (satir.HayvanBasiGunlukKg <= 0)
        {
            e.Valid = false;
            gvSatirlar.SetColumnError(_colKg, "Miktar sıfırdan büyük olmalıdır.");
        }
    }

    /// <summary>Seçili satırı Delete tuşuyla siler.</summary>
    private void GvSatirlar_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && !gvSatirlar.IsNewItemRow(gvSatirlar.FocusedRowHandle) && gvSatirlar.ActiveEditor is null)
        {
            gvSatirlar.DeleteRow(gvSatirlar.FocusedRowHandle);
            e.Handled = true;
        }
    }
}
