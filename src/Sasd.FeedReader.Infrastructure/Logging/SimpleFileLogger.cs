namespace Sasd.FeedReader.Infrastructure.Logging;

/// <summary>
/// Very small file logger used for Milestone 1.
/// This avoids external logging dependencies while still providing useful diagnostics.
/// </summary>
public sealed class SimpleFileLogger
{
    private readonly string _logFilePath;

    /// <summary>
    /// Creates the logger and ensures that the log directory exists.
    /// </summary>
    public SimpleFileLogger(string logFilePath)
    {
        _logFilePath = logFilePath;
        var directory = Path.GetDirectoryName(_logFilePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    /// <summary>
    /// Writes an informational message.
    /// </summary>
    public void Info(string message)
    {
        Write("INFO", message);
    }

    /// <summary>
    /// Writes an error message with optional exception details.
    /// </summary>
    public void Error(string message, Exception? exception = null)
    {
        var fullMessage = exception is null ? message : $"{message} | {exception}";
        Write("ERROR", fullMessage);
    }

    private void Write(string level, string message)
    {
        // Keep logging deliberately simple in Milestone 1.
        // Important privacy rule for later: never log user note contents.
        var line = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff zzz} [{level}] {message}{Environment.NewLine}";
        File.AppendAllText(_logFilePath, line);
    }
}
