using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using MarkItDownAPI.Application.Commands.ConvertUrl;
using MarkItDownAPI.Application.Common.Interfaces;
using MarkItDownAPI.Domain.Entities;

namespace MarkItDownAPI.UnitTests.Commands;

/// <summary>
/// Unit tests for the ConvertUrlCommandHandler.
/// </summary>
public class ConvertUrlCommandHandlerTests
{
    private readonly Mock<IMarkItDownService> _markItDownServiceMock;
    private readonly Mock<ILogger<ConvertUrlCommandHandler>> _loggerMock;
    private readonly ConvertUrlCommandHandler _handler;

    public ConvertUrlCommandHandlerTests()
    {
        _markItDownServiceMock = new Mock<IMarkItDownService>();
        _loggerMock = new Mock<ILogger<ConvertUrlCommandHandler>>();
        _handler = new ConvertUrlCommandHandler(_markItDownServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WhenConversionSucceeds_ReturnsSuccessResult()
    {
        // Arrange
        var url = "https://example.com/page";
        var markdown = "# Example Page\n\nThis is the content.";
        var title = "Example Page";
        var expectedResult = ConversionResult.Success(markdown, title, 150);

        var command = new ConvertUrlCommand { Url = url };

        _markItDownServiceMock
            .Setup(x => x.ConvertUrlAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Markdown.Should().Be(markdown);
        result.Title.Should().Be(title);
    }

    [Fact]
    public async Task Handle_WhenConversionFails_ReturnsFailureResult()
    {
        // Arrange
        var url = "https://example.com/invalid";
        var errorMessage = "Failed to fetch URL";
        var expectedResult = ConversionResult.Failure(errorMessage, 50);

        var command = new ConvertUrlCommand { Url = url };

        _markItDownServiceMock
            .Setup(x => x.ConvertUrlAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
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
        var command = new ConvertUrlCommand { Url = "https://example.com" };

        _markItDownServiceMock
            .Setup(x => x.ConvertUrlAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Network error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Unexpected error");
    }

    [Fact]
    public async Task Handle_WhenCalled_PassesCorrectUrlToService()
    {
        // Arrange
        var expectedUrl = "https://www.youtube.com/watch?v=test123";
        var command = new ConvertUrlCommand { Url = expectedUrl };

        _markItDownServiceMock
            .Setup(x => x.ConvertUrlAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(ConversionResult.Success("# Video", null));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _markItDownServiceMock.Verify(
            x => x.ConvertUrlAsync(expectedUrl, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
