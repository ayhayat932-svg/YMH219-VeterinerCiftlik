using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>Hayvanları listeler; ekleme, düzenleme ve silme işlemlerini başlatır.</summary>
public partial class HayvanListeForm : XtraForm
{
    private readonly HayvanServisi _servis = new();

    public HayvanListeForm()
    {
        InitializeComponent();
        EnumAdlariniGoster<Cinsiyet>(colCinsiyet);
        EnumAdlariniGoster<HayvanDurumu>(colDurum);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode) // Visual Studio tasarımcısında veritabanına bağlanma.
            ListeyiYenile();
    }

    /// <summary>Sütunda "Disi" yerine enum'daki [Display(Name = "Dişi")] adını gösterir.</summary>
    private void EnumAdlariniGoster<TEnum>(GridColumn sutun) where TEnum : struct, Enum
    {
        var editor = new RepositoryItemImageComboBox();
        editor.Items.AddEnum(typeof(TEnum));
        gridControl.RepositoryItems.Add(editor);
        sutun.ColumnEdit = editor;
    }

    private Hayvan? SeciliHayvan => gridView.GetFocusedRow() as Hayvan;

    private void ListeyiYenile(int? secilecekId = null)
    {
        try
        {
            int? id = secilecekId ?? SeciliHayvan?.Id;
            List<Hayvan> hayvanlar = _servis.Listele();
            gridControl.DataSource = hayvanlar;

            // Yenilemeden sonra kullanıcı aynı satırda kalsın.
            int sira = hayvanlar.FindIndex(h => h.Id == id);
            if (sira >= 0)
                gridView.FocusedRowHandle = gridView.GetRowHandle(sira);

            ButonlariGuncelle();
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }
    }

    private void ButonlariGuncelle()
    {
        bool seciliVar = SeciliHayvan is not null;
        btnDuzenle.Enabled = seciliVar;
        btnSil.Enabled = seciliVar;
    }

    /// <summary>Id null ise yeni kayıt, dolu ise düzenleme.</summary>
    private void DuzenlemeFormunuAc(int? hayvanId)
    {
        using var form = new HayvanDuzenleForm(hayvanId);
        if (form.ShowDialog(this) == DialogResult.OK)
            ListeyiYenile(form.KaydedilenId);
    }

    private void SeciliyiDuzenle()
    {
        if (SeciliHayvan is Hayvan hayvan)
            DuzenlemeFormunuAc(hayvan.Id);
    }

    // ---- Olaylar ----

    private void BtnYeni_Click(object sender, EventArgs e) => DuzenlemeFormunuAc(null);

    private void BtnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

    private void BtnYenile_Click(object sender, EventArgs e) => ListeyiYenile();

    private void BtnSil_Click(object sender, EventArgs e)
    {
        if (SeciliHayvan is not Hayvan hayvan)
            return;

        if (!Mesajlar.Onayla(this, $"{hayvan.KupeNo} küpe numaralı hayvan silinsin mi?\nBu işlem geri alınamaz."))
            return;

        try
        {
            _servis.Sil(hayvan.Id);
        }
        catch (Exception ex)
        {
            Mesajlar.Hata(this, ex);
        }

        ListeyiYenile();
    }

    private void GridView_DoubleClick(object sender, EventArgs e)
    {
        // Başlığa ya da boş alana çift tıklanınca form açılmasın, sadece satırda açılsın.
        var konum = gridView.CalcHitInfo(gridControl.PointToClient(MousePosition));
        if (konum.InDataRow)
            SeciliyiDuzenle();
    }

    private void GridView_FocusedRowObjectChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventArgs e)
        => ButonlariGuncelle();
}
