namespace Nufus.Yardimcilar
{
    /// <summary>
    /// Hafta 4: diziler ve static metotlar. Dizi parametre alan, değer döndüren metotlar;
    /// Array.Sort ve params kullanımı.
    /// </summary>
    public static class Istatistik
    {
        public static double Ortalama(int[] dizi)
        {
            if (dizi.Length == 0) return 0;
            int toplam = 0;
            foreach (int x in dizi)
                toplam += x;
            return (double)toplam / dizi.Length;   // (double) olmazsa tam sayı bölmesi yapılır
        }

        public static int EnBuyuk(int[] dizi)
        {
            if (dizi.Length == 0) return 0;
            int enB = dizi[0];
            for (int i = 1; i < dizi.Length; i++)
                if (dizi[i] > enB) enB = dizi[i];
            return enB;
        }

        public static int EnKucuk(int[] dizi)
        {
            if (dizi.Length == 0) return 0;
            int enK = dizi[0];
            for (int i = 1; i < dizi.Length; i++)
                if (dizi[i] < enK) enK = dizi[i];
            return enK;
        }

        /// <summary>Ortanca değer. Orijinal diziyi bozmamak için kopyası sıralanır.</summary>
        public static double Medyan(int[] dizi)
        {
            if (dizi.Length == 0) return 0;
            int[] kopya = (int[])dizi.Clone();
            Array.Sort(kopya);
            int orta = kopya.Length / 2;
            if (kopya.Length % 2 == 1)
                return kopya[orta];
            return (kopya[orta - 1] + kopya[orta]) / 2.0;
        }

        /// <summary>
        /// Değerleri, verilen alt sınırlara göre gruplara ayırıp her gruptaki sayıyı döndürür.
        /// params: GruplaraAyir(yaslar, 0, 18, 30, 45, 65) gibi istenen sayıda sınır verilebilir.
        /// Son grup açık uçludur (65+). İlk sınırın altındaki değerler sayılmaz.
        /// </summary>
        public static int[] GruplaraAyir(int[] degerler, params int[] sinirlar)
        {
            int[] sayilar = new int[sinirlar.Length];
            foreach (int d in degerler)
            {
                for (int i = sinirlar.Length - 1; i >= 0; i--)
                {
                    if (d >= sinirlar[i])
                    {
                        sayilar[i]++;
                        break;
                    }
                }
            }
            return sayilar;
        }

        /// <summary>Sınırlardan "0–17", "18–29", ..., "65+" biçiminde etiketler üretir.</summary>
        public static string[] GrupEtiketleri(params int[] sinirlar)
        {
            string[] etiketler = new string[sinirlar.Length];
            for (int i = 0; i < sinirlar.Length; i++)
            {
                etiketler[i] = i == sinirlar.Length - 1
                    ? $"{sinirlar[i]}+"
                    : $"{sinirlar[i]}–{sinirlar[i + 1] - 1}";
            }
            return etiketler;
        }
    }
}
