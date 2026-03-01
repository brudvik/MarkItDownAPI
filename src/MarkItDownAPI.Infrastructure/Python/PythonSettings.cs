namespace MarkItDownAPI.Infrastructure.Python;

/// <summary>
/// Configuration settings for Python runtime.
/// </summary>
public class PythonSettings
{
    /// <summary>
    /// Configuration section name in appsettings.json.
    /// </summary>
    public const string SectionName = "Python";

    /// <summary>
    /// Gets or sets the path to Python installation directory (e.g., C:\Python312).
    /// If not set, auto-detection will be attempted.
    /// </summary>
    public string? PythonHome { get; set; }

    /// <summary>
    /// Gets or sets the Python DLL filename (e.g., python312.dll).
    /// </summary>
    public string PythonDll { get; set; } = "python312.dll";

    /// <summary>
    /// Gets or sets a value indicating whether LLM-based image descriptions are enabled.
    /// Requires OpenAI API key to be configured.
    /// </summary>
    public bool EnableLlmDescriptions { get; set; }

    /// <summary>
    /// Gets or sets the OpenAI API key for LLM descriptions.
    /// </summary>
    public string? OpenAIApiKey { get; set; }

    /// <summary>
    /// Gets or sets the LLM model to use for descriptions.
    /// </summary>
    public string LlmModel { get; set; } = "gpt-4o";

    /// <summary>
    /// Gets or sets a value indicating whether third-party plugins are enabled.
    /// </summary>
    public bool EnablePlugins { get; set; }

    /// <summary>
    /// Gets or sets the Azure Document Intelligence endpoint (optional).
    /// </summary>
    public string? DocumentIntelligenceEndpoint { get; set; }
}
