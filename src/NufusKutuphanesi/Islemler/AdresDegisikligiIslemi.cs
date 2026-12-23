using Nufus.Hatalar;
using Nufus.Modeller;

namespace Nufus.Islemler
{
    /// <summary>Yerleşim yeri adresi değişikliği.</summary>
    public class AdresDegisikligiIslemi : Islem
    {
        private string eskiAdres = "";

        public AdresDegisikligiIslemi(string tc, Adres yeniAdres) : base(DateTime.Today)
        {
            Tc = (tc ?? "").Trim();
            YeniAdres = yeniAdres ?? throw new GecersizVeriHatasi("Yeni adres boş olamaz.");
        }

        public string Tc { get; }
        public Adres YeniAdres { get; }

        public override IslemTuru Tur => IslemTuru.AdresDegisikligi;

        public override string IlgiliTc => Tc;

        protected internal override void Dogrula(NufusMudurlugu m)
        {
            Vatandas v = m[Tc];
            if (!v.YasiyorMu)
                throw new GecersizIslemHatasi($"{v.TamAd()} vefat etmiş; adres değiştirilemez.");
            if (YeniAdres.BilinmiyorMu)
                throw new GecersizIslemHatasi("Yeni adres belirtilmelidir.");
            if (YeniAdres.Anahtar == v.Adres.Anahtar)
                throw new GecersizIslemHatasi("Yeni adres mevcut adresle aynı.");
        }

        protected internal override void Uygula(NufusMudurlugu m)
        {
            Vatandas v = m[Tc];
            eskiAdres = v.Adres.ToString();
            v.Adres = YeniAdres;
        }

        public override string Aciklama() => $"{Tc} adresi değişti: '{eskiAdres}' → '{YeniAdres}'.";
    }
}
