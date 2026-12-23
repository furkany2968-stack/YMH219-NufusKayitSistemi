using Microsoft.Data.SqlClient;

namespace NufusKutuphanesi.Tests;

/// <summary>
/// Her test için SQL Server'da kendine özel, geçici bir veritabanı adı üretir; test bitince veritabanını siler.
/// Sunucu: NUFUS_TEST_SUNUCU ortam değişkeni, yoksa .\SQLEXPRESS. Gerçek NufusKayitDemo veritabanına dokunulmaz.
/// </summary>
internal sealed class SqlTestVeritabani : IDisposable
{
    public string Sunucu { get; } = Environment.GetEnvironmentVariable("NUFUS_TEST_SUNUCU") is { Length: > 0 } s ? s : @".\SQLEXPRESS";
    public string Ad { get; } = "NufusTest_" + Guid.NewGuid().ToString("N");

    /// <summary>Test veritabanına bağlantı (veritabanı oluşturulmuş olmalı).</summary>
    public SqlConnection Baglan()
    {
        var b = new SqlConnectionStringBuilder
        {
            DataSource = Sunucu, InitialCatalog = Ad, IntegratedSecurity = true, TrustServerCertificate = true
        };
        var c = new SqlConnection(b.ConnectionString);
        c.Open();
        return c;
    }

    /// <summary>Test veritabanında tek bir SQL komutu çalıştırır, varsa ilk değeri döndürür.</summary>
    public object? Calistir(string sql)
    {
        using SqlConnection c = Baglan();
        using var komut = new SqlCommand(sql, c);
        return komut.ExecuteScalar();
    }

    /// <summary>master veritabanında komut çalıştırır (ör. test veritabanını OFFLINE/ONLINE yapmak için).</summary>
    public void MasterdaCalistir(string sql)
    {
        var b = new SqlConnectionStringBuilder
        {
            DataSource = Sunucu, InitialCatalog = "master", IntegratedSecurity = true, TrustServerCertificate = true
        };
        using var c = new SqlConnection(b.ConnectionString);
        c.Open();
        using var komut = new SqlCommand(sql, c);
        komut.ExecuteNonQuery();
    }

    public void Dispose()
    {
        SqlConnection.ClearAllPools();
        var b = new SqlConnectionStringBuilder
        {
            DataSource = Sunucu, InitialCatalog = "master", IntegratedSecurity = true, TrustServerCertificate = true
        };
        using var c = new SqlConnection(b.ConnectionString);
        c.Open();
        using var komut = new SqlCommand(
            $"IF DB_ID(N'{Ad}') IS NOT NULL BEGIN ALTER DATABASE [{Ad}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{Ad}]; END", c);
        komut.ExecuteNonQuery();
    }
}
