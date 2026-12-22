using NyxScriptorium.Application.Exceptions;
using NyxScriptorium.Domain.Sessions;

namespace NyxScriptorium.Application.Interfaces;

/// <summary>Validates and prepares audio files for processing.</summary>
public interface IAudioProcessor
{
    /// <summary>
    /// Performs preliminary validation of the source audio before preparation.
    /// Implementations may validate audio content here or during preparation.
    /// </summary>
    /// <param name="file">The source audio file to validate.</param>
    /// <param name="cancellationToken">A token to cancel the validation operation.</param>
    /// <exception cref="AudioProcessingException">A validation check fails.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task ValidateAsync(AudioFile file, CancellationToken cancellationToken);

    /// <summary>Converts the source audio into the format expected by downstream processing.</summary>
    /// <param name="file">The source audio file to prepare.</param>
    /// <param name="cancellationToken">A token to cancel the preparation operation.</param>
    /// <returns>The prepared audio file.</returns>
    /// <exception cref="AudioProcessingException">The preparation failed.</exception>
    /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
    Task<AudioFile> PrepareAsync(AudioFile file, CancellationToken cancellationToken);
}
