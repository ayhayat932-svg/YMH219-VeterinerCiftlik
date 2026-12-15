using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

public partial class YemlemeDuzenleForm : DuzenlemeFormTemel
{
    private readonly YemlemeServisi _servis = new();
    private readonly EditorButton _rasyondanButonu = new(ButtonPredefines.Glyph) { Caption = "Rasyondan", ToolTip = "Grubun rasyonuna göre miktarı hesapla" };

    public YemlemeDuzenleForm() : this(null) { }

    public YemlemeDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
        dtTarih.Properties.MaxValue = DateTime.Today;
        spnToplamKg.Properties.Buttons.Add(_rasyondanButonu);
        spnToplamKg.ButtonClick += SpnToplamKg_ButtonClick;
    }

    protected override void FormuHazirla()
    {
        lkpGrup.Properties.DataSource = new GrupServisi().Listele();
        lkpYem.Properties.DataSource = new YemServisi().Listele();

        if (KayitId is not int id)
        {
            Text = "Yeni Yemleme Kaydı";
            dtTarih.EditValue = DateTime.Today;
            return;
        }

        YemlemeKaydi kayit = _servis.Getir(id);
        Text = "Yemleme Kaydı Düzenle";
        dtTarih.EditValue = kayit.Tarih;
        lkpGrup.EditValue = kayit.GrupId;
        lkpYem.EditValue = kayit.YemId;
        spnToplamKg.Value = kayit.ToplamKg;
    }

    protected override BaseEntity FormdanOku()
    {
        var kayit = new YemlemeKaydi { Id = KayitId ?? 0 };
        Aktar(dtTarih, () => kayit.Tarih = dtTarih.EditValue as DateTime? ?? throw new ArgumentException("Tarih boş bırakılamaz."));
        Aktar(lkpGrup, () => kayit.GrupId = SecilenId(lkpGrup, "Grup"));
        Aktar(lkpYem, () => kayit.YemId = SecilenId(lkpYem, "Yem"));
        Aktar(spnToplamKg, () => kayit.ToplamKg = spnToplamKg.Value);
        return kayit; // Hayvan sayısını servis grup geçmişinden kendisi hesaplar.
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((YemlemeKaydi)kayit);

    // ---- Olaylar ----

    /// <summary>
    /// Tarih ya da grup değişince o gün gruptaki hayvan sayısı yeniden gösterilir.
    /// Grup değişince yem listesi grubun türüne uygun yemlere (türe özel + ortak) daraltılır.
    /// </summary>
    private void Secim_EditValueChanged(object sender, EventArgs e)
    {
        if (sender == lkpGrup)
            YemListesiniDaralt();

        if (lkpGrup.EditValue is not int grupId || dtTarih.EditValue is not DateTime tarih)
        {
            txtHayvanSayisi.Text = "";
            return;
        }

        try
        {
            txtHayvanSayisi.Text = _servis.HayvanSayisi(grupId, tarih).ToString();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void YemListesiniDaralt()
    {
        try
        {
            var servis = new YemServisi();
            List<Yem> yemler = lkpGrup.GetSelectedDataRow() is Grup grup ? servis.TureUygunlar(grup.HayvanTuruId) : servis.Listele();
            lkpYem.Properties.DataSource = yemler;

            // Seçili yem yeni gruba uygun değilse seçim kaldırılır.
            if (lkpYem.EditValue is int yemId && !yemler.Any(y => y.Id == yemId))
                lkpYem.EditValue = null;
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    /// <summary>"Rasyondan" butonu: rasyondaki hayvan başı miktar × gruptaki hayvan sayısı.</summary>
    private void SpnToplamKg_ButtonClick(object? sender, ButtonPressedEventArgs e)
    {
        if (e.Button != _rasyondanButonu)
            return;

        if (lkpGrup.EditValue is not int grupId || lkpYem.EditValue is not int yemId || dtTarih.EditValue is not DateTime tarih)
        {
            XtraMessageBox.Show(this, "Önce tarih, grup ve yem seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (_servis.RasyonaGoreMiktar(grupId, yemId, tarih) is decimal miktar)
                spnToplamKg.Value = miktar;
            else
                XtraMessageBox.Show(this, "Bu grubun rasyonu yok ya da rasyonda bu yem bulunmuyor.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }
}
