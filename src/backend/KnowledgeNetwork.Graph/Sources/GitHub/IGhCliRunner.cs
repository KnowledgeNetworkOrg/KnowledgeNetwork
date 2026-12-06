namespace KnowledgeNetwork.Graph.Sources.GitHub;

/// <summary>Runs the <c>gh</c> command-line tool, the only way this backend reaches GitHub (ADR-001).</summary>
public interface IGhCliRunner
{
    /// <summary>Runs <c>gh</c> with each argument passed separately and returns its standard output.</summary>
    Task<string> RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken = default);
}
