using Nufus.Modeller;

namespace Nufus
{
    /// <summary>İstatistik ekranında gösterilen özet bilgiler. Yalnızca yaşayan nüfus sayılır.</summary>
    public class IstatistikRaporu
    {
        public static readonly int[] YasSinirlari = { 0, 18, 30, 45, 65 };

        public int ToplamNufus { get; internal set; }
        public int Erkek { get; internal set; }
        public int Kadin { get; internal set; }
        public int VefatEden { get; internal set; }
        public double OrtalamaYas { get; internal set; }
        public double MedyanYas { get; internal set; }
        public Vatandas? EnYasli { get; internal set; }
        public Vatandas? EnGenc { get; internal set; }
        public Dictionary<string, int> IlDagilimi { get; } = new Dictionary<string, int>();
        public Dictionary<string, int> YasGrubuDagilimi { get; } = new Dictionary<string, int>();
        public Dictionary<MedeniHal, int> MedeniHalDagilimi { get; } = new Dictionary<MedeniHal, int>();
    }
}
