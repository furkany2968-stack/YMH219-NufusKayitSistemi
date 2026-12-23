using System.Text;
using Nufus.Modeller;

namespace Nufus.Belgeler
{
    /// <summary>Kişinin kimlik, aile ve adres bilgilerini içeren nüfus kayıt örneği.</summary>
    public class NufusKayitOrnegi : Belge
    {
        private readonly Vatandas v;
        private readonly NufusMudurlugu m;

        public NufusKayitOrnegi(Vatandas vatandas, NufusMudurlugu mudurluk) : base("NKO")
        {
            v = vatandas;
            m = mudurluk;
        }

        public override string Baslik => "NÜFUS KAYIT ÖRNEĞİ";

        protected override string GovdeOlustur()
        {
            var sb = new StringBuilder();
            Vatandas? anne = m.Anne(v), baba = m.Baba(v), es = m.Es(v);

            sb.AppendLine("KİMLİK BİLGİLERİ");
            sb.AppendLine(Satir("T.C. Kimlik No", v.Tc.Deger));
            sb.AppendLine(Satir("Adı", v.Ad));
            sb.AppendLine(Satir("Soyadı", v.Soyad));
            if (v.KizlikSoyadi != null)
                sb.AppendLine(Satir("Önceki Soyadı", v.KizlikSoyadi));
            sb.AppendLine(Satir("Cinsiyeti", EnumMetinleri.Metin(v.Cinsiyet)));
            sb.AppendLine(Satir("Doğum Yeri / Tarihi", $"{v.DogumYeri} / {Tarih(v.DogumTarihi)}"));
            sb.AppendLine(Satir("Medeni Hali", EnumMetinleri.Metin(v.MedeniHal)));
            sb.AppendLine(Satir("Kan Grubu", EnumMetinleri.Metin(v.KanGrubu)));
            sb.AppendLine(Satir("Durumu", v.YasiyorMu ? "Sağ" : $"Ölüm ({Tarih(v.OlumTarihi)})"));
            sb.AppendLine();
            sb.AppendLine("AİLE BİLGİLERİ");
            sb.AppendLine(Satir("Anne Adı", anne != null ? $"{anne.TamAd()} ({anne.Tc})" : "-"));
            sb.AppendLine(Satir("Baba Adı", baba != null ? $"{baba.TamAd()} ({baba.Tc})" : "-"));
            sb.AppendLine(Satir("Eşi", es != null ? $"{es.TamAd()} ({es.Tc})" : "-"));
            sb.AppendLine();
            sb.AppendLine("ADRES BİLGİLERİ");
            sb.AppendLine(Satir("İl / İlçe", $"{v.Adres.Il} / {v.Adres.Ilce}"));
            sb.AppendLine(Satir("Mahalle", v.Adres.Mahalle));
            sb.AppendLine(Satir("Adres", v.Adres.Detay));
            return sb.ToString();
        }
    }
}
