using NyxScriptorium.Application.Exceptions;
using NyxScriptorium.Application.Interfaces;
using NyxScriptorium.Domain.Sessions;
using System.ComponentModel;
using System.Diagnostics;

namespace NyxScriptorium.Processing.Services;

// TODO Implement external service 
public class FfmpegAudioProcessorService : IAudioProcessor
{
    /// <inheritdoc />
    /// <remarks>
    /// Uses FFmpeg available on PATH to create a WAV PCM file in the system temporary
    /// directory. The output uses the source file name with a <c>.wav</c> extension,
    /// and an existing output at that path is overwritten.
    /// </remarks>
    public async Task<AudioFile> PrepareAsync(AudioFile file, CancellationToken cancellationToken)
    {
        var outputPath = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(file.FilePath) + $"{Random.Shared.Next(0, 1_000_000)}" + ".wav");
        var processStartInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true,
            ArgumentList =
                {
                    "-hide_banner",
                    "-loglevel",
                    "error",
                    "-nostdin",
                    "-y",
                    "-i",
                    file.FilePath,
                    "-vn",
                    "-c:a",
                    "pcm_s16le",
                    outputPath,
                }
        };

        using var process = new Process
        {
            StartInfo = processStartInfo
        };

        try
        {
            if (!process.Start())
            {
                throw new AudioProcessingException("FFmpeg not initialized properly.");
            }
        }
        catch (Win32Exception exception)
        {
            throw new AudioProcessingException(
                "Could not start FFmpeg. Ensure it is installed and available on PATH.",
                exception);
        }

        var errorTask = process.StandardError.ReadToEndAsync();
        var outputTask = process.StandardOutput.ReadToEndAsync();

        await process.WaitForExitAsync(cancellationToken);

        string standardError = await errorTask;
        _ = await outputTask;

        if (process.ExitCode != 0)
        {
            throw new AudioProcessingException(
                $"FFmpeg error: {standardError.Trim()}");
        }

        return new AudioFile(outputPath);
    }

    /// <inheritdoc />
    /// <remarks>
    /// This implementation only checks whether the source path exists. FFmpeg checks
    /// whether the file can be decoded during <see cref="PrepareAsync"/>.
    /// </remarks>
    public Task ValidateAsync(AudioFile file, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!File.Exists(file.FilePath))
        {
            throw new AudioProcessingException("Audio file does not exist.");
        }

        return Task.CompletedTask;
    }
}

