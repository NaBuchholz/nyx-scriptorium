using NyxScriptorium.Domain.Sessions;
using NyxScriptorium.Processing.Interfaces;
using NyxScriptorium.Processing.Models;

namespace NyxScriptorium.Processing.Services;

public class WhisperCliProcessRunner : IWhisperProcessRunner
{
    public Task<WhisperProcessResult> RunAsync(AudioFile audio, CancellationToken cancellationToken)
    {
        {
            // TODO: Implement the actual process running logic.  
        }
        return Task.FromResult(new WhisperProcessResult(0, string.Empty, string.Empty));
    }
}
