using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using MarkItDownAPI.Application.Commands.ConvertFile;
using MarkItDownAPI.Application.Common.Interfaces;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.UnitTests.Commands;

/// <summary>
/// Unit tests for the ConvertFileCommandHandler.
/// </summary>
public class ConvertFileCommandHandlerTests
{
    private readonly Mock<IMarkItDownService> _markItDownServiceMock;
    private readonly Mock<ILogger<ConvertFileCommandHandler>> _loggerMock;
    private readonly ConvertFileCommandHandler _handler;

    public ConvertFileCommandHandlerTests()
    {
        _markItDownServiceMock = new Mock<IMarkItDownService>();
        _loggerMock = new Mock<ILogger<ConvertFileCommandHandler>>();
        _handler = new ConvertFileCommandHandler(_markItDownServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenConversionSucceeds_ReturnsSuccessResult()
    {
        // Arrange
        var markdown = "# Test Document\n\nThis is the content.";
        var title = "Test Document";
        var expectedResult = ConversionResult.Success(markdown, title, 100);

        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = "test.pdf",
            FileStream = stream
        };

        _markItDownServiceMock
            .Setup(x => x.ConvertStreamAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Markdown.Should().Be(markdown);
        result.Title.Should().Be(title);
        result.OriginalFileName.Should().Be("test.pdf");
    }

    [Fact]
    public async Task Handle_WhenConversionFails_ReturnsFailureResult()
    {
        // Arrange
        var errorMessage = "File format not supported";
        var expectedResult = ConversionResult.Failure(errorMessage, 50);

        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = "test.xyz",
            FileStream = stream
        };

        _markItDownServiceMock
            .Setup(x => x.ConvertStreamAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(errorMessage);
    }

    [Fact]
    public async Task Handle_WhenServiceThrowsException_ReturnsFailureResult()
    {
        // Arrange
        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = "test.pdf",
            FileStream = stream
        };

        _markItDownServiceMock
            .Setup(x => x.ConvertStreamAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Python engine failed"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Unexpected error");
    }

    [Fact]
    public async Task Handle_WhenCalled_PassesCorrectFileNameToService()
    {
        // Arrange
        var expectedFileName = "document.docx";
        using var stream = new MemoryStream();
        var command = new ConvertFileCommand
        {
            FileName = expectedFileName,
            FileStream = stream
        };

        _markItDownServiceMock
            .Setup(x => x.ConvertStreamAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ConversionResult.Success("# Content", null));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _markItDownServiceMock.Verify(
            x => x.ConvertStreamAsync(It.IsAny<Stream>(), expectedFileName, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
