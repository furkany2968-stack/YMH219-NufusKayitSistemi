using Nufus.Hatalar;
using Nufus.Modeller;

namespace Nufus.Islemler
{
    /// <summary>Ölüm kaydı. Kişi evliyse yaşayan eşinin medeni hali "Dul" olur.</summary>
    public class OlumIslemi : Islem
    {
        public OlumIslemi(string tc, DateTime olumTarihi) : base(olumTarihi)
        {
            Tc = (tc ?? "").Trim();
        }

        public string Tc { get; }

        public override IslemTuru Tur => IslemTuru.Olum;

        public override string IlgiliTc => Tc;

        protected internal override void Dogrula(NufusMudurlugu m)
        {
            GelecekTarihKontrol("Ölüm");
            Vatandas v = m[Tc];
            if (!v.YasiyorMu)
                throw new GecersizIslemHatasi($"{v.TamAd()} için ölüm kaydı zaten var ({v.OlumTarihi:dd.MM.yyyy}).");
            if (Tarih < v.DogumTarihi)
                throw new GecersizIslemHatasi("Ölüm tarihi doğum tarihinden önce olamaz.");
        }

        protected internal override void Uygula(NufusMudurlugu m)
        {
            Vatandas v = m[Tc];
            v.OlumTarihi = Tarih;

            // Ölen kişinin kaydında eşi kalır; yaşayan eş dul olur.
            Vatandas? es = m.Bul(v.EsTc);
            if (es != null && es.YasiyorMu && es.EsTc == v.Tc.Deger)
            {
                es.MedeniHal = MedeniHal.Dul;
                es.EsTc = null;
            }
        }

        public override string Aciklama() => $"{Tc} T.C. numaralı kişi {Tarih:dd.MM.yyyy} tarihinde vefat etti.";
    }
}
