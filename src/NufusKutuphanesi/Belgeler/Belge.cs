using System.Text;
using Nufus.Modeller;

namespace Nufus.Belgeler
{
    /// <summary>
    /// Hafta 9: özet sınıf + arayüz. Her belge başlığını ve gövdesini kendisi üretir (override);
    /// ortak üst bilgi, alt bilgi ve DEMO uyarısı burada eklenir.
    /// Hafta 8: alanlar {etiket,-22} ile sola hizalı biçimlendirilir.
    /// </summary>
    public abstract class Belge : IYazdirilabilir
    {
        private static int sayac;

        protected Belge(string onEk)
        {
            DuzenlenmeTarihi = DateTime.Now;
            int sira = Interlocked.Increment(ref sayac);
            BelgeNo = $"{onEk}-{DuzenlenmeTarihi:yyyyMMdd-HHmmss}-{sira:D3}";
        }

        public string BelgeNo { get; }
        public DateTime DuzenlenmeTarihi { get; }

        public abstract string Baslik { get; }

        protected abstract string GovdeOlustur();

        public string MetinOlarakAl()
        {
            var sb = new StringBuilder();
            string cizgi = new string('=', 72);
            sb.AppendLine(cizgi);
            sb.AppendLine(Ortala(Sabitler.SistemAdi.ToUpper(Yardimcilar.MetinYardimcisi.Turkce), 72));
            sb.AppendLine(Ortala(Baslik, 72));
            sb.AppendLine(cizgi);
            sb.AppendLine(Satir("Belge No", BelgeNo));
            sb.AppendLine(Satir("Düzenlenme Tarihi", DuzenlenmeTarihi.ToString("dd.MM.yyyy HH:mm")));
            sb.AppendLine(new string('-', 72));
            sb.Append(GovdeOlustur());
            sb.AppendLine(new string('-', 72));
            sb.AppendLine(Sabitler.BelgeUyarisi);
            sb.AppendLine(cizgi);
            return sb.ToString();
        }

        /// <summary>"Etiket                : değer" biçiminde hizalı satır.</summary>
        protected static string Satir(string etiket, string? deger) => $"{etiket,-22}: {deger ?? "-"}";

        protected static string Tarih(DateTime? tarih) => tarih.HasValue ? tarih.Value.ToString("dd.MM.yyyy") : "-";

        private static string Ortala(string metin, int genislik)
        {
            if (metin.Length >= genislik) return metin;
            int sol = (genislik - metin.Length) / 2;
            return new string(' ', sol) + metin;
        }
    }
}
