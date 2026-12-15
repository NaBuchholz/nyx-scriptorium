using NyxScriptorium.Domain.Sessions;
using NyxScriptorium.Processing.Models;

namespace NyxScriptorium.Processing.Interfaces;

/// <summary>
/// Runs a local Whisper process and returns its transcription result.
/// </summary>
public interface IWhisperProcessRunner
{
    /// <summary>Runs Whisper for the specified audio file.</summary>
    /// <param name="audio">The audio file to transcribe.</param>
    /// <param name="cancellationToken">A token to cancel the process.</param>
    /// <returns>The process exit code, transcript, and standard error output.</returns>
    public Task<WhisperProcessResult> RunAsync(AudioFile audio, CancellationToken cancellationToken);
}
