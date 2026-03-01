using FluentValidation;

namespace MarkItDownAPI.Application.Commands.ConvertFile;

/// <summary>
/// Validator for the ConvertFileCommand.
/// Ensures all required fields are present and valid before processing.
/// </summary>
public class ConvertFileCommandValidator : AbstractValidator<ConvertFileCommand>
{
    private static readonly string[] SupportedExtensions =
    [
        ".pdf", ".docx", ".doc", ".pptx", ".ppt", ".xlsx", ".xls",
        ".html", ".htm", ".csv", ".json", ".xml", ".txt", ".md",
        ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp",
        ".mp3", ".wav", ".m4a",
        ".zip", ".epub", ".msg", ".eml"
    ];

    /// <summary>
    /// Initializes a new instance of the ConvertFileCommandValidator.
    /// </summary>
    public ConvertFileCommandValidator()
    {
        RuleFor(x => x.FileStream)
            .NotNull()
            .WithMessage("File stream is required");

        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage("File name is required")
            .Must(HaveSupportedExtension)
            .WithMessage(x => $"Unsupported file type. Supported extensions: {string.Join(", ", SupportedExtensions)}");

        RuleFor(x => x.FileSize)
            .GreaterThan(0)
            .WithMessage("File size must be greater than 0")
            .LessThanOrEqualTo(100 * 1024 * 1024)
            .WithMessage("File size must not exceed 100 MB");
    }

    /// <summary>
    /// Checks if the file name has a supported extension.
    /// </summary>
    /// <param name="fileName">The file name to check.</param>
    /// <returns>True if the extension is supported; otherwise, false.</returns>
    private static bool HaveSupportedExtension(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return false;

        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        return !string.IsNullOrEmpty(extension) && SupportedExtensions.Contains(extension);
    }
}
