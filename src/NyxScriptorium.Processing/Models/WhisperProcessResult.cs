namespace NyxScriptorium.Processing.Models;

/// <summary>Contains the result of running the local Whisper process.</summary>
/// <param name="ExitCode">The process exit code.</param>
/// <param name="Transcript">The transcription produced by Whisper.</param>
/// <param name="StandardError">The process standard error output.</param>
public sealed record WhisperProcessResult(
    int ExitCode,
    string Transcript,
    string StandardError);
