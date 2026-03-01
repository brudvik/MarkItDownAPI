using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Python.Runtime;

namespace MarkItDownAPI.Infrastructure.Python;

/// <summary>
/// Manages the Python runtime lifecycle for IIS hosting.
/// Ensures thread-safe initialization and proper cleanup.
/// </summary>
public class PythonEngineService : IDisposable
{
    private readonly PythonSettings _settings;
    private readonly ILogger<PythonEngineService> _logger;
    private static readonly object InitLock = new();
    private static bool _isInitialized;
    private static IntPtr _threadState;

    /// <summary>
    /// Initializes a new instance of the PythonEngineService.
    /// </summary>
    /// <param name="settings">Python configuration settings.</param>
    /// <param name="logger">The logger instance.</param>
    public PythonEngineService(
        IOptions<PythonSettings> settings,
        ILogger<PythonEngineService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
        Initialize();
    }

    /// <summary>
    /// Gets a value indicating whether the Python engine is initialized.
    /// </summary>
    public static bool IsInitialized => _isInitialized;

    private void Initialize()
    {
        lock (InitLock)
        {
            if (_isInitialized)
            {
                return;
            }

            try
            {
                ConfigurePythonEnvironment();

                PythonEngine.Initialize();
                _threadState = PythonEngine.BeginAllowThreads();
                _isInitialized = true;

                _logger.LogInformation("Python engine initialized successfully");

                VerifyMarkItDownInstallation();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Python engine");
                throw;
            }
        }
    }

    private void ConfigurePythonEnvironment()
    {
        if (!string.IsNullOrEmpty(_settings.PythonHome))
        {
            Environment.SetEnvironmentVariable("PYTHONHOME", _settings.PythonHome);
            Runtime.PythonDLL = Path.Combine(_settings.PythonHome, _settings.PythonDll);
            _logger.LogDebug("Using configured Python home: {PythonHome}", _settings.PythonHome);
        }
        else
        {
            var pythonPath = FindPythonInstallation();
            if (pythonPath != null)
            {
                Environment.SetEnvironmentVariable("PYTHONHOME", pythonPath);
                Runtime.PythonDLL = Path.Combine(pythonPath, _settings.PythonDll);
            }
            else
            {
                throw new InvalidOperationException(
                    "Could not find Python installation. Please set Python:PythonHome in configuration.");
            }
        }

        ConfigureFFmpegEnvironment();
    }

    private void ConfigureFFmpegEnvironment()
    {
        var ffmpegPath = FindFFmpegInstallation();
        if (ffmpegPath != null)
        {
            var ffmpegExe = Path.Combine(ffmpegPath, "ffmpeg.exe");
            var ffprobeExe = Path.Combine(ffmpegPath, "ffprobe.exe");

            if (File.Exists(ffmpegExe))
            {
                Environment.SetEnvironmentVariable("FFMPEG_BINARY", ffmpegExe);
                _logger.LogDebug("FFmpeg configured at: {FFmpegPath}", ffmpegExe);
            }

            if (File.Exists(ffprobeExe))
            {
                Environment.SetEnvironmentVariable("FFPROBE_BINARY", ffprobeExe);
                _logger.LogDebug("FFprobe configured at: {FFprobePath}", ffprobeExe);
            }

            // Also add to PATH for subprocess calls
            var currentPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            if (!currentPath.Contains(ffmpegPath, StringComparison.OrdinalIgnoreCase))
            {
                Environment.SetEnvironmentVariable("PATH", $"{ffmpegPath};{currentPath}");
                _logger.LogDebug("Added FFmpeg to PATH: {FFmpegPath}", ffmpegPath);
            }
        }
        else
        {
            _logger.LogWarning(
                "FFmpeg not found. Audio file conversion may not work. " +
                "Install FFmpeg and ensure it's in PATH or at C:\\ffmpeg\\bin");
        }
    }

    private string? FindFFmpegInstallation()
    {
        var possiblePaths = new[]
        {
            @"C:\ffmpeg\bin",
            @"C:\Program Files\ffmpeg\bin",
            @"C:\Program Files (x86)\ffmpeg\bin",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ffmpeg", "bin")
        };

        foreach (var path in possiblePaths)
        {
            if (Directory.Exists(path) && File.Exists(Path.Combine(path, "ffmpeg.exe")))
            {
                _logger.LogInformation("Found FFmpeg installation at: {Path}", path);
                return path;
            }
        }

        // Check if ffmpeg is already in PATH
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (var pathDir in pathEnv.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                if (File.Exists(Path.Combine(pathDir, "ffmpeg.exe")))
                {
                    _logger.LogInformation("Found FFmpeg in PATH at: {Path}", pathDir);
                    return pathDir;
                }
            }
            catch
            {
                // Ignore invalid path entries
            }
        }

        return null;
    }

    private void VerifyMarkItDownInstallation()
    {
        using (Py.GIL())
        {
            try
            {
                dynamic markitdown = Py.Import("markitdown");
                _logger.LogInformation("MarkItDown module loaded successfully");
            }
            catch (PythonException ex)
            {
                _logger.LogError(ex, "MarkItDown module not found. Run: pip install 'markitdown[all]'");
                throw new InvalidOperationException(
                    "MarkItDown Python package not installed. Run: pip install 'markitdown[all]'", ex);
            }
        }
    }

    private string? FindPythonInstallation()
    {
        var possiblePaths = GetPossiblePythonPaths();

        foreach (var path in possiblePaths.Where(p => !string.IsNullOrEmpty(p)))
        {
            if (Directory.Exists(path) && File.Exists(Path.Combine(path!, _settings.PythonDll)))
            {
                _logger.LogInformation("Found Python installation at: {Path}", path);
                return path;
            }
        }

        _logger.LogWarning("Could not auto-detect Python installation");
        return null;
    }

    private static IEnumerable<string?> GetPossiblePythonPaths()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        return
        [
            Environment.GetEnvironmentVariable("PYTHONHOME"),
            @"C:\Python312",
            @"C:\Python311",
            @"C:\Python310",
            Path.Combine(localAppData, "Programs", "Python", "Python312"),
            Path.Combine(localAppData, "Programs", "Python", "Python311"),
            Path.Combine(localAppData, "Programs", "Python", "Python310")
        ];
    }

    /// <summary>
    /// Gets the Python version.
    /// </summary>
    /// <returns>The Python version string.</returns>
    public string? GetPythonVersion()
    {
        if (!_isInitialized)
        {
            return null;
        }

        try
        {
            using (Py.GIL())
            {
                dynamic sys = Py.Import("sys");
                return sys.version.ToString();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get Python version");
            return null;
        }
    }

    /// <summary>
    /// Gets the MarkItDown library version.
    /// </summary>
    /// <returns>The MarkItDown version string.</returns>
    public string? GetMarkItDownVersion()
    {
        if (!_isInitialized)
        {
            return null;
        }

        try
        {
            using (Py.GIL())
            {
                dynamic markitdown = Py.Import("markitdown");
                return markitdown.__version__.ToString();
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to get MarkItDown version");
            return null;
        }
    }

    /// <summary>
    /// Disposes the Python engine and releases resources.
    /// </summary>
    public void Dispose()
    {
        lock (InitLock)
        {
            if (_isInitialized)
            {
                PythonEngine.EndAllowThreads(_threadState);
                PythonEngine.Shutdown();
                _isInitialized = false;
                _logger.LogInformation("Python engine shutdown");
            }
        }
    }
}
