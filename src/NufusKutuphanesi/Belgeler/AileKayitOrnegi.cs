using System.Text;
using Nufus.Modeller;

namespace Nufus.Belgeler
{
    /// <summary>Kişinin anne, baba, eş, çocuk ve kardeşlerini tablo halinde listeleyen belge.</summary>
    public class AileKayitOrnegi : Belge
    {
        private readonly Vatandas v;
        private readonly NufusMudurlugu m;

        public AileKayitOrnegi(Vatandas vatandas, NufusMudurlugu mudurluk) : base("AKO")
        {
            v = vatandas;
            m = mudurluk;
        }

        public override string Baslik => "AİLE KAYIT ÖRNEĞİ";

        protected override string GovdeOlustur()
        {
            var sb = new StringBuilder();
            sb.AppendLine(Satir("Kişi", $"{v.TamAd()} ({v.Tc})"));
            sb.AppendLine();
            // Hafta 8: string.Format ile hizalama (negatif genişlik = sola hizalı)
            sb.AppendLine(string.Format("{0,-10} {1,-11} {2,-26} {3,-10} {4,-8}", "Yakınlık", "T.C. No", "Adı Soyadı", "D. Tarihi", "Durumu"));
            sb.AppendLine(new string('-', 72));

            Ekle(sb, "Kendisi", v);
            Ekle(sb, "Annesi", m.Anne(v));
            Ekle(sb, "Babası", m.Baba(v));
            Ekle(sb, "Eşi", m.Es(v));
            foreach (Vatandas c in m.Cocuklar(v))
                Ekle(sb, c.Cinsiyet == Cinsiyet.Erkek ? "Oğlu" : "Kızı", c);
            foreach (Vatandas k in m.Kardesler(v))
                Ekle(sb, "Kardeşi", k);
            return sb.ToString();
        }

        private static void Ekle(StringBuilder sb, string yakinlik, Vatandas? kisi)
        {
            if (kisi == null) return;
            string durum = kisi.YasiyorMu ? "Sağ" : "Ölüm";
            string ad = kisi.TamAd();
            if (ad.Length > 26) ad = ad.Substring(0, 25) + "…";
            sb.AppendLine(string.Format("{0,-10} {1,-11} {2,-26} {3,-10} {4,-8}",
                yakinlik, kisi.Tc.Deger, ad, kisi.DogumTarihi.ToString("dd.MM.yyyy"), durum));
        }
    }
}
