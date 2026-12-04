using NyxScriptorium.Application.Exceptions;
using NyxScriptorium.Domain.Sessions;
using NyxScriptorium.Processing.Services;

namespace NyxScriptorium.Tests.Processing.Services;

public class FfmpegAudioProcessorServiceTests
{
    private AudioFile _file = null!;
    private FfmpegAudioProcessorService _sut = null!;

    [SetUp]
    public void Setup()
    {
        _sut = new FfmpegAudioProcessorService();
        _file = new AudioFile(Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "Audio",
            "valid-short.mp3"));
    }

    [Test]
    public void ValidateAsync_ShouldFail_WhenFileDoesNotExist()
    {
        // Arrange
        var missingFile = new AudioFile(Path.Combine(TestContext.CurrentContext.TestDirectory, "missing-audio.wav"));

        // Act
        var exception = Assert.ThrowsAsync<AudioProcessingException>(
            () => _sut.ValidateAsync(
                missingFile,
                CancellationToken.None));

        // Assert
        exception.Should().NotBeNull();
    }

    [Test]
    public async Task ValidateAsync_ShouldComplete_WhenFileExists()
    {
        // Arrange
        Func<Task> act = () => _sut.ValidateAsync(
            _file,
            CancellationToken.None);

        // Act
        var assertion = act.Should().NotThrowAsync();

        // Assert
        await assertion;
    }

    [Test]
    public async Task ValidateAsync_ShouldComplete_WhenFileExistsButIsNotAudio()
    {
        var inputPath = Path.Combine(
            Path.GetTempPath(),
            $"invalid-audio-{Guid.NewGuid():N}.txt");
        await File.WriteAllTextAsync(inputPath, "not audio");

        try
        {
            Func<Task> act = () => _sut.ValidateAsync(
                new AudioFile(inputPath),
                CancellationToken.None);

            await act.Should().NotThrowAsync();
        }
        finally
        {
            File.Delete(inputPath);
        }
    }

    [Test]
    [Category("Integration")]
    public async Task PrepareAsync_ShouldCreateWavOutput_WhenInputIsValid()
    {
        var inputPath = Path.Combine(
            Path.GetTempPath(),
            $"valid-audio-{Guid.NewGuid():N}.mp3");
        var outputPath = Path.ChangeExtension(inputPath, ".wav");
        File.Copy(_file.FilePath, inputPath);

        try
        {
            var preparedFile = await _sut.PrepareAsync(
                new AudioFile(inputPath),
                CancellationToken.None);

            preparedFile.FilePath.Should().Be(outputPath);
            File.Exists(outputPath).Should().BeTrue();
            new FileInfo(outputPath).Length.Should().BeGreaterThan(0);
        }
        finally
        {
            File.Delete(inputPath);
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }

    [Test]
    [Category("Integration")]
    public async Task PrepareAsync_ShouldFail_WhenInputIsNotAudio()
    {
        var inputPath = Path.Combine(
            Path.GetTempPath(),
            $"invalid-audio-{Guid.NewGuid():N}.txt");
        var outputPath = Path.ChangeExtension(inputPath, ".wav");
        await File.WriteAllTextAsync(inputPath, "not audio");

        try
        {
            Func<Task> act = async () => await _sut.PrepareAsync(
                new AudioFile(inputPath),
                CancellationToken.None);

            var exception = await act.Should().ThrowAsync<AudioProcessingException>();
            exception.Which.Message.Should().Contain("FFmpeg error");
        }
        finally
        {
            File.Delete(inputPath);
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
        }
    }
}
