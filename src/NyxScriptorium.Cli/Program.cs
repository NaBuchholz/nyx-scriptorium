using NyxScriptorium.Application.Services;
using NyxScriptorium.Domain.Enums;
using NyxScriptorium.Domain.Sessions;
using NyxScriptorium.Processing.Services;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: NyxScriptorium.Cli <audio-file-path>");
    return 2;
}

var audioFile = new AudioFile(Path.GetFullPath(args[0]));

Console.WriteLine($"Audio file received: {audioFile.FilePath}");

var session = new SessionContext();

session.AddAudioFile(audioFile);

var processor = new FfmpegAudioProcessorService();

var pipeline = new AudioPipeline(processor);
var result = await pipeline.RunAsync(session, CancellationToken.None);
var job = result.Session.Job;

if (job is null)
{
    Console.Error.WriteLine("Processing job was not created.");
    return 1;
}

foreach (var step in job.Steps)
{
    var status = $"{step.Name}: {step.Status}";
    if (step.Status == StepStatus.Failed)
    {
        status += $" ({step.FailureReason})";
    }

    Console.WriteLine(status);
}

Console.WriteLine($"Job status: {job.Status}");

if (job.Status == JobStatus.Completed && result.Context?.PreparedAudio is { } preparedAudio)
{
    Console.WriteLine($"Prepared audio file: {preparedAudio.FilePath}");
}

return job.Status == JobStatus.Completed ? 0 : 1;
