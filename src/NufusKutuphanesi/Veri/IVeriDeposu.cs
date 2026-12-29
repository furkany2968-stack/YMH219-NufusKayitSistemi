using Nufus.Gunluk;

namespace Nufus.Veri
{
    /// <summary>
    /// Hafta 9: arayüz. Verinin nerede saklandığı (CSV dosyası, SQL Server) uygulamanın geri kalanını ilgilendirmez;
    /// hepsi bu üç metot üzerinden kullanılır (çok biçimlilik).
    /// </summary>
    public interface IVeriDeposu
    {
        /// <summary>Depoda kayıtlı veri var mı?</summary>
        bool VeriVarMi();

        /// <summary>Tüm veriyi okuyup yeni bir müdürlük nesnesi kurar. Bozuk kayıtlar atlanır ve günlüğe yazılır.</summary>
        NufusMudurlugu Yukle(Gunlukcu? gunluk = null);

        /// <summary>Müdürlüğün güncel halini depoya yazar.</summary>
        void Kaydet(NufusMudurlugu m);
    }
}
