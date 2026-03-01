namespace MarkItDownAPI.Domain.Enums;

/// <summary>
/// Supported file format categories for conversion.
/// </summary>
public enum FileCategory
{
    /// <summary>
    /// Document formats (PDF, DOCX, PPTX, XLSX).
    /// </summary>
    Document,

    /// <summary>
    /// Text-based formats (HTML, CSV, JSON, XML, TXT, MD).
    /// </summary>
    Text,

    /// <summary>
    /// Image formats (JPG, PNG, GIF, BMP, TIFF, WEBP).
    /// </summary>
    Image,

    /// <summary>
    /// Audio formats (MP3, WAV, M4A).
    /// </summary>
    Audio,

    /// <summary>
    /// Archive formats (ZIP).
    /// </summary>
    Archive,

    /// <summary>
    /// E-book formats (EPUB).
    /// </summary>
    Ebook,

    /// <summary>
    /// Email formats (MSG, EML).
    /// </summary>
    Email,

    /// <summary>
    /// Unknown or unsupported format.
    /// </summary>
    Unknown
}
