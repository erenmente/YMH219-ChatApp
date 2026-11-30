using System.Text;

namespace ChatApp.Client.Services;

/// <summary>
/// Sohbet geçmişini yerel bir .txt dosyasına kaydeder.
/// </summary>
public class ChatHistoryService
{
    public string CreateDefaultFileName(string username)
    {
        string safeName = string.Concat(username.Split(Path.GetInvalidFileNameChars()));
        return $"sohbet_{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
    }

    /// <summary>
    /// Satırları başlık bilgisiyle birlikte UTF-8 olarak yazar. Dosya hataları çağırana iletilir.
    /// </summary>
    public void Save(string filePath, string username, IEnumerable<string> lines)
    {
        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);

        writer.WriteLine("# YMH219 Chat - Sohbet Geçmişi");
        writer.WriteLine($"# Kullanıcı : {username}");
        writer.WriteLine($"# Kayıt     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine(new string('-', 60));

        foreach (string line in lines.Where(l => l.Length > 0))
        {
            writer.WriteLine(line);
        }
    }
}
