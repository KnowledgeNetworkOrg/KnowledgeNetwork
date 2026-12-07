namespace KnowledgeNetwork.Graph.Sources.GitHub;

/// <summary>A <c>gh</c> failure with a sentence a person can act on; <see cref="Detail"/> is for logs only.</summary>
public sealed class GitHubCliException : Exception
{
    public GitHubCliException(string userMessage, string? detail = null, Exception? innerException = null)
        : base(userMessage, innerException)
    {
        Detail = detail;
    }

    public string UserMessage => Message;

    public string? Detail { get; }
}
