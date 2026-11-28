namespace KeyEventLogger.Services;

/// <summary>Kayıt dosyası yazılırken oluşan hataları anlaşılır bir mesajla iletir.</summary>
public class LogFileException : Exception
{
    public LogFileException(string message, Exception inner) : base(message, inner)
    {
    }
}
