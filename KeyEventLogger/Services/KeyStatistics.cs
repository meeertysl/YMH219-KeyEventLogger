using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>Kayıtlardan toplam tuş sayısı ve en sık kullanılan tuşları hesaplar.</summary>
public static class KeyStatistics
{
    /// <summary>Basılan (KeyDown) toplam tuş sayısı.</summary>
    public static int TotalKeyPresses(IEnumerable<KeyLogEntry> entries) =>
        entries.Count(e => e.Type == KeyEventType.KeyDown);

    /// <summary>En çok basılan tuşlar (ana tuş adına göre), çoktan aza.</summary>
    public static IReadOnlyList<(string Key, int Count)> MostUsed(IEnumerable<KeyLogEntry> entries, int top = 3) =>
        entries
            .Where(e => e.Type == KeyEventType.KeyDown)
            .GroupBy(e => e.Key)
            .Select(g => (Key: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Key, StringComparer.CurrentCulture)
            .Take(top)
            .ToList();

    /// <summary>Durum çubuğunda gösterilecek özet metin.</summary>
    public static string Summary(IReadOnlyCollection<KeyLogEntry> entries)
    {
        int total = TotalKeyPresses(entries);
        if (total == 0)
        {
            return "Toplam tuş: 0";
        }

        string top = string.Join(", ", MostUsed(entries).Select(x => $"{x.Key} ({x.Count})"));
        return $"Toplam tuş: {total}  |  En sık: {top}";
    }
}
