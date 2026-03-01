using FluentAssertions;
using MarkItDownAPI.Application.Commands.ConvertUrl;

namespace MarkItDownAPI.UnitTests.Validators;

/// <summary>
/// Unit tests for the ConvertUrlCommandValidator.
/// </summary>
public class ConvertUrlCommandValidatorTests
{
    private readonly ConvertUrlCommandValidator _validator;

    public ConvertUrlCommandValidatorTests()
    {
        _validator = new ConvertUrlCommandValidator();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_WhenUrlIsNullOrEmpty_ReturnsValidationError(string? url)
    {
        // Arrange
        var command = new ConvertUrlCommand { Url = url! };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Url));
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://invalid.com")]
    [InlineData("file:///local/path")]
    [InlineData("javascript:alert(1)")]
    public async Task Validate_WhenUrlIsInvalid_ReturnsValidationError(string url)
    {
        // Arrange
        var command = new ConvertUrlCommand { Url = url };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Url));
    }

    [Theory]
    [InlineData("https://example.com")]
    [InlineData("http://example.com/page")]
    [InlineData("https://www.youtube.com/watch?v=abc123")]
    [InlineData("https://example.com/path/to/page.html")]
    public async Task Validate_WhenUrlIsValid_ReturnsSuccess(string url)
    {
        // Arrange
        var command = new ConvertUrlCommand { Url = url };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WhenUrlExceedsMaxLength_ReturnsValidationError()
    {
        // Arrange
        var longUrl = "https://example.com/" + new string('a', 2048);
        var command = new ConvertUrlCommand { Url = longUrl };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Url));
    }
}
