namespace Nufus.Modeller
{
    /// <summary>
    /// Hafta 5'teki "Ev" sınıfının karşılığı: aynı adreste oturan kişileri bir arada tutar.
    /// Hafta 3: composition (Hane, bir Vatandas listesine sahiptir).
    /// </summary>
    public class Hane
    {
        private readonly List<Vatandas> uyeler = new List<Vatandas>();

        public Hane(Adres adres)
        {
            Adres = adres;
        }

        public Adres Adres { get; }

        public IReadOnlyList<Vatandas> Uyeler => uyeler;

        public void UyeEkle(Vatandas v)
        {
            if (!uyeler.Contains(v))
                uyeler.Add(v);
        }

        public double OrtalamaYas()
        {
            if (uyeler.Count == 0) return 0;
            int toplam = 0;
            foreach (Vatandas v in uyeler)
                toplam += v.YasHesapla();
            return (double)toplam / uyeler.Count;
        }

        public Vatandas? EnYasli()
        {
            Vatandas? enYasli = null;
            foreach (Vatandas v in uyeler)
            {
                if (enYasli == null || v.DogumTarihi < enYasli.DogumTarihi)
                    enYasli = v;
            }
            return enYasli;
        }
    }
}
