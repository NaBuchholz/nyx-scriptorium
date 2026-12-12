using NyxScriptorium.Domain.Sessions;

namespace NyxScriptorium.Application.Interfaces;

/// <summary>
/// Defines an asynchronous service for transcribing audio files.
/// </summary>
public interface ITranscriptionService
{
    /// <summary>Transcribes the specified audio file.</summary>
    /// <param name="audio">The audio file to transcribe.</param>
    /// <param name="cancellationToken">A token to cancel the transcription operation.</param>
    /// <returns>A task containing the transcribed text.</returns>
    public Task<string> TranscribeAsync(AudioFile audio, CancellationToken cancellationToken);
}
