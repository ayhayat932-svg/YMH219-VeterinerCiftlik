using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Tüm kayıt formlarının ortak atası: Kaydet/İptal butonları, hata simgeleri ve kaydetme akışı.
/// Ekleme ve güncelleme aynı formu kullanır (KayitId null ise yeni kayıt).
/// </summary>
public partial class DuzenlemeFormTemel : XtraForm
{
    /// <summary>Null ise yeni kayıt, dolu ise o kayıt düzenleniyor.</summary>
    protected int? KayitId { get; }

    /// <summary>Kaydetme başarılıysa kaydın Id'si; liste ekranı bu satırı seçer.</summary>
    public int KaydedilenId { get; private set; }

    /// <summary>Visual Studio tasarımcısı parametresiz kurucu ister.</summary>
    public DuzenlemeFormTemel() : this(null) { }

    protected DuzenlemeFormTemel(int? kayitId)
    {
        InitializeComponent();
        Gorunum.OneCikar(btnKaydet, "icon builder/actions_check");
        KayitId = kayitId;
    }

    // ---- Alt sınıfların dolduracağı metotlar ----

    /// <summary>Açılır listeleri doldurur, düzenlemede kaydın değerlerini kutulara yazar.</summary>
    protected virtual void FormuHazirla() => throw new NotImplementedException();

    /// <summary>Kutulardaki değerlerden yeni bir nesne oluşturur. Her atama Aktar() ile yapılmalıdır.</summary>
    protected virtual BaseEntity FormdanOku() => throw new NotImplementedException();

    protected virtual void Kaydet(BaseEntity kayit) => throw new NotImplementedException();

    // ---- Ortak akış ----

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        try
        {
            FormuHazirla();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
            DialogResult = DialogResult.Cancel; // Veri gelmediyse form açık kalmasın.
        }
    }

    /// <summary>
    /// Entity'nin property'si geçersiz değeri reddederse (ArgumentException)
    /// ilgili kutunun yanında kırmızı hata simgesi gösterilir.
    /// </summary>
    protected void Aktar(Control kutu, Action atama)
    {
        try
        {
            atama();
        }
        catch (ArgumentException ex)
        {
            hataGosterici.SetError(kutu, ex.Message);
        }
    }

    /// <summary>Zorunlu açılır listeden seçilen kaydın Id'sini verir, seçim yoksa hata fırlatır.</summary>
    protected static int SecilenId(LookUpEdit kutu, string alanAdi) =>
        kutu.EditValue as int? ?? throw new ArgumentException($"{alanAdi} seçilmelidir.");

    private void BtnKaydet_Click(object sender, EventArgs e)
    {
        hataGosterici.ClearErrors();
        BaseEntity kayit = FormdanOku();
        if (hataGosterici.HasErrors)
            return;

        try
        {
            Kaydet(kayit);
            KaydedilenId = kayit.Id;
            DialogResult = DialogResult.OK; // Formu kapatır.
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex); // Form açık kalır, kullanıcı düzeltip tekrar dener.
        }
    }

    /// <summary>İsteğe bağlı açılır listelerdeki çarpı (X) butonu seçimi temizler.</summary>
    protected void Lookup_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Clear)
            ((BaseEdit)sender).EditValue = null; // LookUpEdit ya da boş bırakılabilen ImageComboBoxEdit.
    }
}
