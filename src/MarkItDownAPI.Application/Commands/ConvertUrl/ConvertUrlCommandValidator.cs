using FluentValidation;

namespace MarkItDownAPI.Application.Commands.ConvertUrl;

/// <summary>
/// Validator for the ConvertUrlCommand.
/// Ensures the URL is present and in a valid format.
/// </summary>
public class ConvertUrlCommandValidator : AbstractValidator<ConvertUrlCommand>
{
    private const int MaxUrlLength = 2048;

    /// <summary>
    /// Initializes a new instance of the ConvertUrlCommandValidator.
    /// </summary>
    public ConvertUrlCommandValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .WithMessage("URL is required")
            .MaximumLength(MaxUrlLength)
            .WithMessage($"URL must not exceed {MaxUrlLength} characters")
            .Must(BeAValidUrl)
            .WithMessage("URL must be a valid HTTP or HTTPS URL");
    }

    /// <summary>
    /// Validates that the string is a valid HTTP or HTTPS URL.
    /// </summary>
    /// <param name="url">The URL string to validate.</param>
    /// <returns>True if the URL is valid; otherwise, false.</returns>
    private static bool BeAValidUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
