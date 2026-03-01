using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Python.Runtime;
using MarkItDownAPI.Application.Common.Interfaces;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.Infrastructure.Python;

/// <summary>
/// Service for converting documents to Markdown using the MarkItDown Python library.
/// Implements the application layer interface for dependency inversion.
/// </summary>
public class MarkItDownService : IMarkItDownService
{
    private readonly PythonSettings _settings;
    private readonly PythonEngineService _pythonEngine;
    private readonly ILogger<MarkItDownService> _logger;
    private readonly string _tempDirectory;

    private static readonly string[] SupportedExtensions =
    [
        // Documents
        ".pdf", ".docx", ".doc", ".pptx", ".ppt", ".xlsx", ".xls",
        // Text formats
        ".html", ".htm", ".csv", ".json", ".xml", ".txt", ".md",
        // Images
        ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp",
        // Audio
        ".mp3", ".wav", ".m4a",
        // Archives
        ".zip",
        // eBooks
        ".epub",
        // Email
        ".msg", ".eml"
    ];

    /// <summary>
    /// Initializes a new instance of the MarkItDownService.
    /// </summary>
    /// <param name="settings">Python configuration settings.</param>
    /// <param name="pythonEngine">The Python engine service.</param>
    /// <param name="logger">The logger instance.</param>
    public MarkItDownService(
        IOptions<PythonSettings> settings,
        PythonEngineService pythonEngine,
        ILogger<MarkItDownService> logger)
    {
        _settings = settings.Value;
        _pythonEngine = pythonEngine;
        _logger = logger;
        _tempDirectory = Path.Combine(Path.GetTempPath(), "MarkItDownAPI");
        Directory.CreateDirectory(_tempDirectory);
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertFileAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("File not found: {FilePath}", filePath);
                return ConversionResult.Failure($"File not found: {filePath}", stopwatch.ElapsedMilliseconds);
            }

            _logger.LogDebug("Converting file: {FilePath}", filePath);

            var result = await Task.Run(() => ExecuteConversion(filePath), cancellationToken);
            stopwatch.Stop();

            return result with { ProcessingTimeMs = stopwatch.ElapsedMilliseconds };
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("File conversion cancelled: {FilePath}", filePath);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting file: {FilePath}", filePath);
            return ConversionResult.Failure(ex.Message, stopwatch.ElapsedMilliseconds);
        }
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertStreamAsync(
        Stream stream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var tempFile = Path.Combine(_tempDirectory, $"{Guid.NewGuid()}_{fileName}");

        try
        {
            _logger.LogDebug("Saving stream to temp file for conversion: {FileName}", fileName);

            await using (var fileStream = File.Create(tempFile))
            {
                await stream.CopyToAsync(fileStream, cancellationToken);
            }

            var result = await ConvertFileAsync(tempFile, cancellationToken);
            return result with { ProcessingTimeMs = stopwatch.ElapsedMilliseconds };
        }
        finally
        {
            CleanupTempFile(tempFile);
        }
    }

    /// <inheritdoc />
    public async Task<ConversionResult> ConvertUrlAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            _logger.LogDebug("Converting URL: {Url}", url);

            var result = await Task.Run(() => ExecuteUrlConversion(url), cancellationToken);
            stopwatch.Stop();

            return result with { ProcessingTimeMs = stopwatch.ElapsedMilliseconds };
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("URL conversion cancelled: {Url}", url);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting URL: {Url}", url);
            return ConversionResult.Failure(ex.Message, stopwatch.ElapsedMilliseconds);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<string> GetSupportedExtensions() => SupportedExtensions;

    /// <inheritdoc />
    public Task<HealthInfo> GetHealthInfoAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var pythonVersion = _pythonEngine.GetPythonVersion();
            var markItDownVersion = _pythonEngine.GetMarkItDownVersion();
            var isInitialized = PythonEngineService.IsInitialized;

            return Task.FromResult(new HealthInfo(
                PythonEngineInitialized: isInitialized,
                MarkItDownAvailable: isInitialized && markItDownVersion != null,
                PythonVersion: pythonVersion,
                MarkItDownVersion: markItDownVersion,
                ErrorMessage: null));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting health info");
            return Task.FromResult(new HealthInfo(
                PythonEngineInitialized: false,
                MarkItDownAvailable: false,
                PythonVersion: null,
                MarkItDownVersion: null,
                ErrorMessage: ex.Message));
        }
    }

    private ConversionResult ExecuteConversion(string filePath)
    {
        using (Py.GIL())
        {
            try
            {
                dynamic markitdown = Py.Import("markitdown");
                dynamic md = CreateMarkItDownInstance(markitdown);

                dynamic result = md.convert(filePath);

                return ConversionResult.Success(
                    markdown: result.text_content?.ToString() ?? string.Empty,
                    title: result.title?.ToString());
            }
            catch (PythonException ex)
            {
                _logger.LogError(ex, "Python error during file conversion");
                return ConversionResult.Failure(FormatPythonError(ex, filePath));
            }
        }
    }

    private ConversionResult ExecuteUrlConversion(string url)
    {
        using (Py.GIL())
        {
            try
            {
                dynamic markitdown = Py.Import("markitdown");
                dynamic md = CreateMarkItDownInstance(markitdown);

                dynamic result = md.convert(url);

                return ConversionResult.Success(
                    markdown: result.text_content?.ToString() ?? string.Empty,
                    title: result.title?.ToString());
            }
            catch (PythonException ex)
            {
                _logger.LogError(ex, "Python error during URL conversion");
                return ConversionResult.Failure($"Python error: {ex.Message}");
            }
        }
    }

    private dynamic CreateMarkItDownInstance(dynamic markitdown)
    {
        var kwargs = new PyDict();
        kwargs["enable_plugins"] = _settings.EnablePlugins.ToPython();

        ConfigureLlmClient(kwargs);
        ConfigureDocumentIntelligence(kwargs);

        return markitdown.MarkItDown.Invoke(Array.Empty<PyObject>(), kwargs);
    }

    private void ConfigureLlmClient(PyDict kwargs)
    {
        if (!_settings.EnableLlmDescriptions || string.IsNullOrEmpty(_settings.OpenAIApiKey))
        {
            return;
        }

        try
        {
            dynamic openai = Py.Import("openai");
            dynamic client = openai.OpenAI(api_key: _settings.OpenAIApiKey);
            kwargs["llm_client"] = client;
            kwargs["llm_model"] = _settings.LlmModel.ToPython();
            _logger.LogDebug("LLM client configured for image descriptions");
        }
        catch (PythonException ex)
        {
            _logger.LogWarning(ex, "Could not initialize OpenAI client");
        }
    }

    private void ConfigureDocumentIntelligence(PyDict kwargs)
    {
        if (string.IsNullOrEmpty(_settings.DocumentIntelligenceEndpoint))
        {
            return;
        }

        kwargs["docintel_endpoint"] = _settings.DocumentIntelligenceEndpoint.ToPython();
        _logger.LogDebug("Document Intelligence configured");
    }

    private void CleanupTempFile(string tempFile)
    {
        if (!File.Exists(tempFile))
        {
            return;
        }

        try
        {
            File.Delete(tempFile);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to cleanup temp file: {TempFile}", tempFile);
        }
    }

    private static string FormatPythonError(PythonException ex, string filePath)
    {
        var message = ex.Message;
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        // Audio file transcription errors
        if (message.Contains("AudioConverter") && message.Contains("RequestError"))
        {
            return "Audio transcription failed. MarkItDown uses speech recognition to convert " +
                   "audio files, which requires external API access. The audio file may be too long, " +
                   "in an unsupported format, or the speech recognition service is unavailable.";
        }

        // Audio file with ffmpeg issues
        if (message.Contains("AudioConverter") && message.Contains("FileNotFoundError"))
        {
            return "FFmpeg not found. Audio file conversion requires FFmpeg to be installed. " +
                   "Run Install.ps1 or install FFmpeg manually and ensure it's in PATH.";
        }

        // Generic file not found
        if (message.Contains("FileNotFoundError"))
        {
            return $"File processing failed: required dependency not found. " +
                   $"Ensure all dependencies are installed for {extension} files.";
        }

        // OCR/Image processing errors
        if (message.Contains("OCR") || message.Contains("tesseract"))
        {
            return "OCR processing failed. Image text extraction requires Tesseract OCR " +
                   "to be installed and configured.";
        }

        return $"Python error: {message}";
    }
}
