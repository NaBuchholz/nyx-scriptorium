using Moq;
using NyxScriptorium.Application.Exceptions;
using NyxScriptorium.Domain.Sessions;
using NyxScriptorium.Processing.Interfaces;
using NyxScriptorium.Processing.Models;
using NyxScriptorium.Processing.Services;

namespace NyxScriptorium.Tests.Processing.Services;

[TestFixture]
public class WhisperTranscriptionServiceTests
{
    private Mock<IWhisperProcessRunner> _processRunner = null!;
    private WhisperTranscriptionService _sut = null!;
    private AudioFile _audio = null!;

    [SetUp]
    public void SetUp()
    {
        _processRunner = new Mock<IWhisperProcessRunner>();
        _sut = new WhisperTranscriptionService(_processRunner.Object);
        _audio = new AudioFile(Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "Audio",
            "valid-short.mp3"));
    }

    [Test]
    public async Task TranscribeAsync_ShouldReturnTranscript_WhenWhisperSucceeds()
    {
        // Arrange
        const string transcript = "Recognized words.";
        _processRunner
            .Setup(x => x.RunAsync(_audio, CancellationToken.None))
            .ReturnsAsync(new WhisperProcessResult(0, transcript, string.Empty));

        // Act
        var result = await _sut.TranscribeAsync(_audio, CancellationToken.None);

        // Assert
        result.Should().Be(transcript);
        _processRunner.Verify(
            x => x.RunAsync(_audio, CancellationToken.None),
            Times.Once);
    }

    [Test]
    public async Task TranscribeAsync_ShouldThrowAudioProcessingException_WhenWhisperFails()
    {
        // Arrange
        _processRunner
            .Setup(x => x.RunAsync(_audio, CancellationToken.None))
            .ReturnsAsync(new WhisperProcessResult(1, string.Empty, "Model could not be loaded."));

        // Act
        Func<Task> act = () => _sut.TranscribeAsync(_audio, CancellationToken.None);

        // Assert
        var exception = await act.Should().ThrowAsync<AudioProcessingException>();
        exception.Which.Message.Should().Contain("Model could not be loaded.");
        _processRunner.Verify(
            x => x.RunAsync(_audio, CancellationToken.None),
            Times.Once);
    }

    [Test]
    public async Task TranscribeAsync_ShouldPropagateCancellation_WhenWhisperIsCancelled()
    {
        // Arrange
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();
        var cancellationToken = cancellationSource.Token;

        _processRunner
            .Setup(x => x.RunAsync(_audio, cancellationToken))
            .ThrowsAsync(new OperationCanceledException(cancellationToken));

        // Act
        Func<Task> act = () => _sut.TranscribeAsync(_audio, cancellationToken);

        // Assert
        var exception = await act.Should().ThrowAsync<OperationCanceledException>();
        exception.Which.CancellationToken.Should().Be(cancellationToken);
        _processRunner.Verify(
            x => x.RunAsync(_audio, cancellationToken),
            Times.Once);
    }
}
