namespace KnowledgeNetwork.Graph.Model;

public sealed class Graph
{
    public Graph(IEnumerable<Node> nodes, IEnumerable<Edge> edges)
    {
        Nodes = Array.AsReadOnly(nodes.ToArray());
        Edges = Array.AsReadOnly(edges.ToArray());
    }

    public IReadOnlyList<Node> Nodes { get; }

    public IReadOnlyList<Edge> Edges { get; }
}
