using System.IO;

namespace AgriMunim.Desktop.Services;

/// <summary>One file per day, so a crash leaves evidence the owner can hand over.</summary>
public sealed class AppLogger
{
    private readonly object _gate = new();

    public AppLogger(string folder)
    {
        Folder = folder;
        Directory.CreateDirectory(folder);
    }

    public string Folder { get; }

    public void Info(string source, string message) => Write("INFO", source, message);

    public void Error(string source, string message) => Write("ERROR", source, message);

    private void Write(string level, string source, string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {source}: {message}{Environment.NewLine}";
        lock (_gate)
        {
            try
            {
                File.AppendAllText(Path.Combine(Folder, $"agrimunim-{DateTime.Now:yyyy-MM-dd}.log"), line);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
