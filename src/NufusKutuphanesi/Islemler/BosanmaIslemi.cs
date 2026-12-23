using Nufus.Hatalar;
using Nufus.Modeller;

namespace Nufus.Islemler
{
    /// <summary>Boşanma kaydı. Kadın evlilik öncesi soyadına döner.</summary>
    public class BosanmaIslemi : Islem
    {
        public BosanmaIslemi(string tc, DateTime bosanmaTarihi) : base(bosanmaTarihi)
        {
            Tc = (tc ?? "").Trim();
        }

        public string Tc { get; }

        public override IslemTuru Tur => IslemTuru.Bosanma;

        public override string IlgiliTc => Tc;

        protected internal override void Dogrula(NufusMudurlugu m)
        {
            GelecekTarihKontrol("Boşanma");
            Vatandas v = m[Tc];
            if (!v.YasiyorMu)
                throw new GecersizIslemHatasi($"{v.TamAd()} vefat etmiş; boşanma kaydı yapılamaz.");
            if (v.MedeniHal != MedeniHal.Evli || v.EsTc == null)
                throw new GecersizIslemHatasi($"{v.TamAd()} evli değil.");
            if (m.Bul(v.EsTc) == null)
                throw new GecersizIslemHatasi($"{v.TamAd()} kişisinin eş kaydı bulunamadı.");
        }

        protected internal override void Uygula(NufusMudurlugu m)
        {
            Vatandas v = m[Tc];
            Vatandas es = m[v.EsTc!];
            foreach (Vatandas kisi in new[] { v, es })
            {
                kisi.MedeniHal = MedeniHal.Bosanmis;
                kisi.EsTc = null;
                if (kisi.KizlikSoyadi != null)
                {
                    kisi.Soyad = kisi.KizlikSoyadi;
                    kisi.KizlikSoyadi = null;
                }
            }
        }

        public override string Aciklama() => $"{Tc} T.C. numaralı kişi {Tarih:dd.MM.yyyy} tarihinde boşandı.";
    }
}
