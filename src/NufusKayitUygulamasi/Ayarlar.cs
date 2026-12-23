using System.IO;
using System.Text.Json;

namespace NufusKayitUygulamasi;

/// <summary>
/// Bağlanılacak SQL Server ayarları. Programın yanındaki ayarlar.json dosyasında saklanır.
/// Dosya yoksa ya da okunamazsa varsayılanlar kullanılır (.\SQLEXPRESS / NufusKayitDemo).
/// </summary>
public sealed class Ayarlar
{
    public const string VarsayilanSunucu = @".\SQLEXPRESS";
    public const string VarsayilanVeritabani = "NufusKayitDemo";

    public string Sunucu { get; set; } = VarsayilanSunucu;
    public string Veritabani { get; set; } = VarsayilanVeritabani;

    public static string VarsayilanYol => Path.Combine(AppContext.BaseDirectory, "ayarlar.json");

    public static Ayarlar Yukle(string yol)
    {
        try
        {
            if (File.Exists(yol) && JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol)) is { } a
                && !string.IsNullOrWhiteSpace(a.Sunucu) && !string.IsNullOrWhiteSpace(a.Veritabani))
                return a;
        }
        catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
        {
            // bozuk ya da okunamayan ayar dosyası: varsayılanlarla devam edilir
        }
        return new Ayarlar();
    }

    public void Kaydet(string yol) =>
        File.WriteAllText(yol, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));

    public override string ToString() => $"{Sunucu} / {Veritabani}";
}
