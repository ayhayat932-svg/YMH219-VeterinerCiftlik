using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;

namespace VeterinerCiftlik.UI;

/// <summary>
/// Aşı programı: hangi türe, hangi aşı, kaç günde bir. Aşı adı önerileri seçilen türün kategorisinde
/// daha önce kullanılan adlardan gelir (aşı kayıtlarındaki adla aynı yazılsın ki takip eşleşsin).
/// </summary>
public partial class AsiProgramiDuzenleForm : DuzenlemeFormTemel
{
    private readonly AsiProgramiServisi _servis = new();
    private List<HayvanTuru> _turler = [];

    public AsiProgramiDuzenleForm() : this(null) { }

    public AsiProgramiDuzenleForm(int? kayitId) : base(kayitId)
    {
        InitializeComponent();
    }

    protected override void FormuHazirla()
    {
        _turler = new HayvanTuruServisi().Listele();
        lkpTur.Properties.DataSource = _turler;

        if (KayitId is not int id)
        {
            Text = "Yeni Aşı Programı";
            spnTekrarGun.Value = 180;
            return;
        }

        AsiProgrami program = _servis.Getir(id);
        Text = $"Aşı Programı Düzenle - {program.AsiAdi}";
        lkpTur.EditValue = program.HayvanTuruId;
        cmbAsiAdi.Text = program.AsiAdi;
        spnTekrarGun.Value = program.TekrarGun;
    }

    protected override BaseEntity FormdanOku()
    {
        var program = new AsiProgrami { Id = KayitId ?? 0 };
        Aktar(lkpTur, () => program.HayvanTuruId = SecilenId(lkpTur, "Hayvan türü"));
        Aktar(cmbAsiAdi, () => program.AsiAdi = cmbAsiAdi.Text);
        Aktar(spnTekrarGun, () => program.TekrarGun = (int)spnTekrarGun.Value);
        return program;
    }

    protected override void Kaydet(BaseEntity kayit) => _servis.Kaydet((AsiProgrami)kayit);

    // ---- Olaylar ----

    /// <summary>Tür seçilince aşı adı önerileri o türün kategorisinde kullanılan adlar olur.</summary>
    private void LkpTur_EditValueChanged(object sender, EventArgs e)
    {
        cmbAsiAdi.Properties.Items.Clear();
        if (_turler.FirstOrDefault(t => t.Id == lkpTur.EditValue as int?) is HayvanTuru tur)
            cmbAsiAdi.Properties.Items.AddRange(new AsiKaydiServisi().AsiAdlari(tur.Kategori));
    }
}