namespace KnowledgeNetwork.Graph.Model;

public sealed record Edge(string From, string To, EdgeKind Kind, Origin Origin);
