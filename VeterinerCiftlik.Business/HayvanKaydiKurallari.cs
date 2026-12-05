using VeterinerCiftlik.DataAccess;
using VeterinerCiftlik.Entities;
using VeterinerCiftlik.Entities.Enums;

namespace VeterinerCiftlik.Business;

/// <summary>Tartım ve süt kaydı gibi tek bir hayvana ait günlük kayıtların ortak kuralları.</summary>
internal static class HayvanKaydiKurallari
{
    /// <summary>
    /// Hayvan var mı, tarih hayvanın çiftlikte olduğu döneme düşüyor mu?
    /// Yeni kayıt sadece aktif hayvana girilebilir; satılmış hayvanın eski kaydı ise düzeltilebilir.
    /// </summary>
    internal static Hayvan Denetle(IIsBirimi isBirimi, int hayvanId, DateTime tarih, int? eskiHayvanId)
    {
        Hayvan hayvan = isBirimi.Repo<Hayvan>().Getir(hayvanId)
            ?? throw new IsKuraliException("Hayvan seçilmelidir.");

        if (hayvanId != eskiHayvanId && hayvan.Durum != HayvanDurumu.Aktif)
            throw new IsKuraliException($"{hayvan.KupeNo} aktif değil (satılmış ya da ölmüş), yeni kayıt girilemez.");

        if (tarih.Date < hayvan.GirisTarihi.Date)
            throw new IsKuraliException(
                $"Tarih, {hayvan.KupeNo} küpe numaralı hayvanın çiftliğe giriş tarihinden ({hayvan.GirisTarihi:dd.MM.yyyy}) önce olamaz.");

        return hayvan;
    }
}
