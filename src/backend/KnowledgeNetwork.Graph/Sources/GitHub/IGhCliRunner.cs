namespace KnowledgeNetwork.Graph.Sources.GitHub;

/// <summary>Runs the <c>gh</c> command-line tool, the only way this backend reaches GitHub (ADR-001).</summary>
public interface IGhCliRunner
{
    /// <summary>Runs <c>gh</c> with each argument passed separately and returns its standard output.</summary>
    /// <remarks>
    /// Arguments are never joined into one command line, so a title or cursor cannot be read as a
    /// flag. A run that has not finished after 60 seconds is stopped. Every failure — <c>gh</c>
    /// missing, not signed in, no access, timed out — arrives as a <see cref="GitHubCliException"/>
    /// whose message a person can act on; cancellation by the caller is the one exception.
    /// </remarks>
    Task<string> RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken = default);
}
