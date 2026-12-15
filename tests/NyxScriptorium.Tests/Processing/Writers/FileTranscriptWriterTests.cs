using NyxScriptorium.Processing.Writers;

namespace NyxScriptorium.Tests.Processing.Writers;

[TestFixture]
public class FileTranscriptWriterTests
{
    private string _temporaryDirectory = null!;
    private string _outputDirectory = null!;
    private FileTranscriptWriter _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _temporaryDirectory = Path.Combine(
            Path.GetTempPath(),
            $"file-transcript-writer-tests-{Guid.NewGuid():N}");
        _outputDirectory = Path.Combine(_temporaryDirectory, "transcripts");
        _sut = new FileTranscriptWriter(_outputDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_temporaryDirectory))
        {
            Directory.Delete(_temporaryDirectory, recursive: true);
        }
    }

    [Test]
    public async Task WriteTranscriptionAsync_ShouldCreateFileWithTranscript_WhenCalled()
    {
        // Arrange
        const string transcription = "Recognized words.";

        // Act
        await _sut.WriteTranscriptionAsync(transcription, CancellationToken.None);

        // Assert
        Directory.Exists(_outputDirectory).Should().BeTrue();
        var files = Directory.GetFiles(_outputDirectory, "*.txt");
        files.Should().ContainSingle();
        (await File.ReadAllTextAsync(files[0])).Should().Be(transcription);
    }

    [Test]
    public async Task WriteTranscriptionAsync_ShouldCreateUniqueFiles_WhenCalledMoreThanOnce()
    {
        // Arrange
        const string firstTranscription = "First transcript.";
        const string secondTranscription = "Second transcript.";

        // Act
        await _sut.WriteTranscriptionAsync(firstTranscription, CancellationToken.None);
        await _sut.WriteTranscriptionAsync(secondTranscription, CancellationToken.None);

        // Assert
        var files = Directory.GetFiles(_outputDirectory, "*.txt");
        files.Should().HaveCount(2);
        var contents = await Task.WhenAll(files.Select(file => File.ReadAllTextAsync(file)));
        contents.Should().BeEquivalentTo(new[] { firstTranscription, secondTranscription });
    }

    [Test]
    public async Task WriteTranscriptionAsync_ShouldPropagateCancellation_WhenTokenIsCancelled()
    {
        // Arrange
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();

        // Act
        Func<Task> act = () => _sut.WriteTranscriptionAsync(
            "Recognized words.",
            cancellationSource.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Test]
    public async Task WriteTranscriptionAsync_ShouldPropagateIOException_WhenOutputDirectoryIsAFile()
    {
        // Arrange
        Directory.CreateDirectory(_temporaryDirectory);
        var outputPath = Path.Combine(_temporaryDirectory, "not-a-directory");
        await File.WriteAllTextAsync(outputPath, "blocking file");
        var sut = new FileTranscriptWriter(outputPath);

        // Act
        Func<Task> act = () => sut.WriteTranscriptionAsync(
            "Recognized words.",
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<IOException>();
    }
}
