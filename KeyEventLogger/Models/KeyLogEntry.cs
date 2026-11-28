namespace KeyEventLogger.Models;

public enum KeyEventType
{
    KeyDown,
    KeyUp
}

/// <summary>
/// Bir tuş olayının kaydı: ne zaman, hangi tuş, basma mı bırakma mı.
/// </summary>
public class KeyLogEntry
{
    public DateTime Timestamp { get; }
    public KeyEventType Type { get; }

    /// <summary>Ana tuşun adı (ör. "A", "Space", "Enter").</summary>
    public string Key { get; }

    /// <summary>Birlikte basılı değiştirici tuşlar (ör. "Ctrl+Shift+"); yoksa boş.</summary>
    public string Modifiers { get; }

    public KeyLogEntry(DateTime timestamp, KeyEventType type, string key, string modifiers = "")
    {
        Timestamp = timestamp;
        Type = type;
        Key = key;
        Modifiers = modifiers;
    }

    /// <summary>Değiştiricilerle birlikte tam tuş adı (ör. "Ctrl+C").</summary>
    public string FullKeyName => Modifiers + Key;

    /// <summary>Ekranda ve dosyada kullanılan tek satırlık gösterim.</summary>
    public override string ToString() =>
        $"{Timestamp:dd.MM.yyyy HH:mm:ss.fff} | {Type,-7} | {FullKeyName}";
}
