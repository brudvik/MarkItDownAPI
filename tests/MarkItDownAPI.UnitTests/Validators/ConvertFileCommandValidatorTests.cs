using FluentAssertions;
using MarkItDownAPI.Application.Commands.ConvertFile;

namespace MarkItDownAPI.UnitTests.Validators;

/// <summary>
/// Unit tests for the ConvertFileCommandValidator.
/// </summary>
public class ConvertFileCommandValidatorTests
{
    private readonly ConvertFileCommandValidator _validator;

    public ConvertFileCommandValidatorTests()
    {
        _validator = new ConvertFileCommandValidator();
    }

    [Fact]
    public async Task Validate_WhenFileStreamIsNull_ReturnsValidationError()
    {
        // Arrange
        var command = new ConvertFileCommand
        {
            FileName = "test.pdf",
            FileStream = null!
        };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.FileStream));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_WhenFileNameIsNullOrEmpty_ReturnsValidationError(string? fileName)
    {
        // Arrange
        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = fileName!,
            FileStream = stream
        };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.FileName));
    }

    [Fact]
    public async Task Validate_WhenValidCommand_ReturnsSuccess()
    {
        // Arrange
        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = "document.pdf",
            FileStream = stream,
            FileSize = 1024
        };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(".pdf")]
    [InlineData(".docx")]
    [InlineData(".pptx")]
    [InlineData(".xlsx")]
    [InlineData(".html")]
    [InlineData(".jpg")]
    [InlineData(".mp3")]
    public async Task Validate_WhenSupportedExtension_ReturnsSuccess(string extension)
    {
        // Arrange
        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = $"document{extension}",
            FileStream = stream,
            FileSize = 1024
        };

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
