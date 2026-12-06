namespace KnowledgeNetwork.Graph.Sources.GitHub;

public sealed record BoardIssue(
    int Number,
    string Title,
    string Url,
    string State,
    string Repository,
    BoardIssue? Parent,
    IReadOnlyList<BoardIssue> BlockedBy);
