using NyxScriptorium.Application.Interfaces;

namespace NyxScriptorium.Processing.Writers;

/// <summary>
/// Writes transcription results to uniquely named text files in a configured directory.
/// </summary>
public class FileTranscriptWriter : ITranscriptWriter
{
    private readonly string _outputDirectory;

    /// <summary>Initializes a writer for the specified output directory.</summary>
    /// <param name="outputDirectory">The directory where transcript files are written.</param>
    /// <exception cref="ArgumentException">
    /// The output directory is null, empty, or consists only of white-space characters.
    /// </exception>
    public FileTranscriptWriter(string outputDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);
        _outputDirectory = outputDirectory;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Creates the output directory if it does not exist and writes the transcription
    /// to a uniquely named text file. File-system and cancellation exceptions propagate
    /// to the caller.
    /// </remarks>
    public Task WriteTranscriptionAsync(string transcription, CancellationToken cancellationToken)
    {
        var fileName = $"nyx-transcript-{Guid.NewGuid():N}.txt";

        Directory.CreateDirectory(_outputDirectory);

        var filePath = Path.Combine(_outputDirectory, fileName);

        return File.WriteAllTextAsync(filePath, transcription, cancellationToken);
    }
}
