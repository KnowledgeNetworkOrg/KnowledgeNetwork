using System.ComponentModel;
using System.Diagnostics;

namespace KnowledgeNetwork.Graph.Sources.GitHub;

public sealed class GhCliRunner : IGhCliRunner
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    public async Task<string> RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken = default)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo("gh")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            },
        };

        foreach (var argument in arguments)
        {
            process.StartInfo.ArgumentList.Add(argument);
        }

        try
        {
            process.Start();
        }
        catch (Win32Exception exception)
        {
            throw new GitHubCliException(
                "GitHub's command-line tool (gh) is not installed or not on PATH. Install it from https://cli.github.com, then run `gh auth login`.",
                exception.Message,
                exception);
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        var standardOutput = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var standardError = process.StandardError.ReadToEndAsync(timeout.Token);

        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            TryKill(process);
            if (cancellationToken.IsCancellationRequested)
            {
                throw;
            }

            throw new GitHubCliException("GitHub did not answer within 60 seconds. Try again.");
        }

        var output = await standardOutput;
        var error = await standardError;

        if (process.ExitCode != 0)
        {
            throw Failure(error);
        }

        return output;
    }

    private static GitHubCliException Failure(string standardError)
    {
        if (standardError.Contains("gh auth login", StringComparison.OrdinalIgnoreCase)
            || standardError.Contains("not logged in", StringComparison.OrdinalIgnoreCase)
            || standardError.Contains("authentication", StringComparison.OrdinalIgnoreCase)
            || standardError.Contains("HTTP 401", StringComparison.OrdinalIgnoreCase)
            || standardError.Contains("HTTP 403", StringComparison.OrdinalIgnoreCase))
        {
            return new GitHubCliException(
                "GitHub rejected the signed-in account. Run `gh auth login` and try again.",
                standardError);
        }

        return new GitHubCliException(
            "GitHub's command-line tool (gh) could not read the board. Check that it is installed, run `gh auth login`, and that your account can open the board.",
            standardError);
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
        }
        catch (Win32Exception)
        {
        }
    }
}
