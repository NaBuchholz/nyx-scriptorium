using NyxScriptorium.Application.Exceptions;
using NyxScriptorium.Application.Interfaces;
using NyxScriptorium.Domain.Sessions;
using NyxScriptorium.Processing.Interfaces;

namespace NyxScriptorium.Processing.Services;

/// <summary>Transcribes audio using a local Whisper process.</summary>
/// <param name="processRunner">Executes the Whisper process.</param>
public class WhisperTranscriptionService(IWhisperProcessRunner processRunner) : ITranscriptionService
{
    /// <inheritdoc />
    public async Task<string> TranscribeAsync(AudioFile audio, CancellationToken cancellationToken)
    {
        var result = await processRunner.RunAsync(audio, cancellationToken);
        if (result.ExitCode != 0)
        {
            throw new AudioProcessingException(
                $"Whisper process exited with code {result.ExitCode}: {result.StandardError}");
        }
        // TODO: Handle the case where the transcription is empty
        //TODO: Return the actual transcription instead of an empty string
        return result.Transcript;
    }
}
