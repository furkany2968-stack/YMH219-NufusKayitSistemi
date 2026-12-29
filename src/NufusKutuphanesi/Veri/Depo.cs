using Nufus.Hatalar;
using Nufus.Modeller;

namespace Nufus.Veri
{
    /// <summary>Hafta 10: olay için temsilci (delegate). Generic olduğu için her türle kullanılabilir.</summary>
    public delegate void DepoOlayHandler<T>(T eleman);

    /// <summary>
    /// Hafta 10: şablon tip (generic) depo. Hem Vatandas hem Personel için aynı sınıf kullanılır:
    /// Depo&lt;Vatandas&gt;, Depo&lt;Personel&gt;.
    /// "where T : class, IAnahtarli" kısıtı: yalnızca anahtarı olan sınıf türleri saklanabilir.
    /// Geçersiz erişimde kendi istisnalarımızı fırlatır, ekleme/silmede olay tetikler.
    /// </summary>
    public class Depo<T> where T : class, IAnahtarli
    {
        // Hızlı arama için sözlük, ekleme sırasını korumak için liste.
        private readonly Dictionary<string, T> sozluk = new Dictionary<string, T>();
        private readonly List<T> liste = new List<T>();

        public event DepoOlayHandler<T>? ElemanEklendi;
        public event DepoOlayHandler<T>? ElemanSilindi;

        public int Sayi => liste.Count;

        public void Ekle(T eleman)
        {
            if (sozluk.ContainsKey(eleman.Anahtar))
                throw new KayitZatenVarHatasi(eleman.Anahtar);

            sozluk.Add(eleman.Anahtar, eleman);
            liste.Add(eleman);

            if (ElemanEklendi != null)       // dinleyen varsa
                ElemanEklendi(eleman);       // olayı tetikle
        }

        public T Getir(string anahtar)
        {
            if (!sozluk.TryGetValue(anahtar, out T? eleman))
                throw new KayitBulunamadiHatasi(anahtar);
            return eleman;
        }

        public bool TryGetir(string? anahtar, out T? eleman)
        {
            if (anahtar != null && sozluk.TryGetValue(anahtar, out eleman))
                return true;
            eleman = null;
            return false;
        }

        public bool VarMi(string? anahtar) => anahtar != null && sozluk.ContainsKey(anahtar);

        public void Sil(string anahtar)
        {
            T eleman = Getir(anahtar);   // yoksa KayitBulunamadiHatasi fırlatır
            sozluk.Remove(anahtar);
            liste.Remove(eleman);

            if (ElemanSilindi != null)
                ElemanSilindi(eleman);
        }

        /// <summary>Elemanların salt-okunur listesi (ekleme sırasıyla).</summary>
        public IReadOnlyList<T> Tumu() => liste.AsReadOnly();

        public void Temizle()
        {
            sozluk.Clear();
            liste.Clear();
        }
    }
}
