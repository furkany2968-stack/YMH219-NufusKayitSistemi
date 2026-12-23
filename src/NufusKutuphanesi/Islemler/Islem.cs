using Nufus.Modeller;

namespace Nufus.Islemler
{
    /// <summary>
    /// Hafta 9: özet (abstract) sınıf ve çok biçimlilik.
    /// Her nüfus işlemi (doğum, evlilik, boşanma, ölüm, adres) bu sınıftan türer ve
    /// Dogrula/Uygula/Aciklama metotlarını kendine göre override eder.
    /// NufusMudurlugu.IslemYap(Islem) hangi işlem gelirse gelsin aynı kodla çalışır.
    /// </summary>
    public abstract class Islem
    {
        protected Islem(DateTime tarih)
        {
            Tarih = tarih.Date;
        }

        /// <summary>Olayın tarihi (doğum günü, evlilik günü, ölüm günü...).</summary>
        public DateTime Tarih { get; }

        public abstract IslemTuru Tur { get; }

        /// <summary>İşlem kaydında görünecek kişinin T.C. numarası.</summary>
        public abstract string IlgiliTc { get; }

        /// <summary>Kurallara uymayan işlemde GecersizIslemHatasi fırlatır. Hiçbir veriyi değiştirmez.</summary>
        protected internal abstract void Dogrula(NufusMudurlugu m);

        /// <summary>Doğrulanmış işlemi kayıtlara uygular.</summary>
        protected internal abstract void Uygula(NufusMudurlugu m);

        public abstract string Aciklama();

        /// <summary>Ortak kural: olay tarihi gelecekte olamaz.</summary>
        protected void GelecekTarihKontrol(string olay)
        {
            if (Tarih > DateTime.Today)
                throw new Hatalar.GecersizIslemHatasi($"{olay} tarihi gelecekte olamaz.");
        }
    }
}
