using DevExpress.XtraEditors.Controls;

namespace VeterinerCiftlik.UI;

/// <summary>
/// DevExpress mesaj kutularının buton yazılarını Türkçeleştirir.
/// Çok biçimlilik: DevExpress metni Localizer üzerinden ister, bizim override ettiğimiz metot çalışır.
/// </summary>
public class TurkceLocalizer : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "İptal",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        _ => base.GetLocalizedString(id)
    };
}
