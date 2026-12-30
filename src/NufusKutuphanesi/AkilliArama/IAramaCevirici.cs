namespace Nufus.AkilliArama
{
    /// <summary>
    /// Türkçe arama cümlesini filtreye çevirir. Hafta 9: arayüz — ekran, cevabın Gemini'den mi
    /// yoksa denemedeki sahte çeviriciden mi geldiğini bilmez.
    /// </summary>
    public interface IAramaCevirici
    {
        Task<AramaFiltresi> CevirAsync(string cumle, CancellationToken iptal = default);
    }
}
