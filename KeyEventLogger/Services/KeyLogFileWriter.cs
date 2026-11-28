using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Tuş kayıtlarını kullanıcının seçtiği yerel .txt dosyasına yazar.
/// Veri yalnızca bu dosyaya yazılır; başka bir yere gönderilmez.
/// </summary>
public static class KeyLogFileWriter
{
    public static void Save(string path, IEnumerable<KeyLogEntry> entries)
    {
        try
        {
            using var writer = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            writer.WriteLine("# Key Event Logger kaydı (yalnızca uygulama penceresi etkinken alınan tuşlar)");
            writer.WriteLine($"# Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine("# Zaman | Olay | Tuş");
            foreach (KeyLogEntry entry in entries)
            {
                writer.WriteLine(entry.ToString());
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new LogFileException($"Kayıt dosyası yazılamadı: {ex.Message}", ex);
        }
    }
}
