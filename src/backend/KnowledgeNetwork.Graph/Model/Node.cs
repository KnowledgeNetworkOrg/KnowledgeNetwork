namespace KnowledgeNetwork.Graph.Model;

public sealed record Node(
    string Id,
    NodeKind Kind,
    string Title,
    int Number,
    string Repository,
    string Url,
    NodeState State,
    string? Status,
    bool OnBoard,
    Origin Origin);
