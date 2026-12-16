using VeterinerCiftlik.Business;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.UI;

/// <summary>Tartım, süt gibi hayvana ait kayıt formlarındaki "Hayvan" listesini hazırlar.</summary>
internal static class HayvanSecimi
{
    /// <summary>
    /// Aktif hayvanlar listelenir. Düzenlenen eski kayıt satılmış bir hayvana aitse
    /// o hayvan da listede kalır, yoksa kutu boş görünürdü.
    /// </summary>
    /// <summary>Formlarda başlık ve etiketler için hayvanın kendisi (türüyle); bulunamazsa null.</summary>
    internal static Hayvan? Getir(int? hayvanId) =>
        hayvanId is int id ? Listele(id).FirstOrDefault(h => h.Id == id) : null;

    /// <summary>Form başlığına eklenecek kimlik: " - Küpe No: TR-100", " - Kümes / Sürü: Kümes 1", " - Adı: Karayel".</summary>
    internal static string Kimlik(Hayvan? hayvan) =>
        hayvan is null ? "" : $" - {hayvan.HayvanTuru.Kategori.KimlikEtiketi()}: {hayvan.KupeNo}";

    /// <param name="sadeceDisiler">Süt kaydı için: sadece dişiler, kanatlı sürüler hariç.</param>
    internal static List<Hayvan> Listele(int? mevcutHayvanId, bool sadeceDisiler = false) =>
        new HayvanServisi().Listele()
            .Where(h => (h.Durum == HayvanDurumu.Aktif || h.Id == mevcutHayvanId)
                        && (!sadeceDisiler || (h.Cinsiyet == Cinsiyet.Disi && h.HayvanTuru.Kategori != HayvanKategorisi.Kanatli)))
            .ToList();
}
