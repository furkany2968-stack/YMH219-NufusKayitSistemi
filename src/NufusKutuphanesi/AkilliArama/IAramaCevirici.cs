namespace Nufus.AkilliArama
{
    /// <summary>
    /// Türkçe arama cümlesini filtreye çevirir. Hafta 9: arayüz — ekran, cevabın Claude'dan mı
    /// yoksa denemedeki sahte çeviriciden mi geldiğini bilmez.
    /// </summary>
    public interface IAramaCevirici
    {
        Task<AramaFiltresi> CevirAsync(string cumle, CancellationToken iptal = default);
    }
}
