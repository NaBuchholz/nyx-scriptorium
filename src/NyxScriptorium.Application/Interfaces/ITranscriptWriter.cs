namespace NyxScriptorium.Application.Interfaces;

/// <summary>
/// Defines a storage-independent contract for asynchronously writing transcription text.
/// </summary>
public interface ITranscriptWriter
{
    /// <summary>Writes the specified transcription.</summary>
    /// <param name="transcription">The transcription text to write.</param>
    /// <param name="cancellationToken">A token to cancel the write operation.</param>
    /// <returns>A task representing the asynchronous write operation.</returns>
    public Task WriteTranscriptionAsync(string transcription, CancellationToken cancellationToken);
}
