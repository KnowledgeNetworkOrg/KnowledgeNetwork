using KnowledgeNetwork.Graph.Model;
using GraphModel = KnowledgeNetwork.Graph.Model.Graph;

namespace KnowledgeNetwork.Graph.Sources.GitHub;

public static class BoardGraph
{
    public static GraphModel From(IReadOnlyList<BoardItem> items)
    {
        var nodes = new Dictionary<string, Node>(StringComparer.Ordinal);
        var edges = new Dictionary<(string From, string To, EdgeKind Kind), Edge>();

        foreach (var item in items)
        {
            if (item.Issue is not { } issue)
            {
                continue;
            }

            var id = Id(issue);
            if (!nodes.ContainsKey(id))
            {
                nodes.Add(id, OnBoardNode(issue, item.Status, id));
            }
        }

        foreach (var item in items)
        {
            if (item.Issue is not { } issue)
            {
                continue;
            }

            var id = Id(issue);

            if (issue.Parent is { } parent)
            {
                var parentId = Id(parent);
                nodes.TryAdd(parentId, OffBoardNode(parent, id, "parent"));
                AddEdge(edges, id, parentId, EdgeKind.SubIssueOf, "parent");
            }

            foreach (var blocker in issue.BlockedBy)
            {
                var blockerId = Id(blocker);
                nodes.TryAdd(blockerId, OffBoardNode(blocker, id, "blockedBy"));
                AddEdge(edges, id, blockerId, EdgeKind.BlockedBy, "blockedBy");
            }
        }

        return new GraphModel(
            nodes.Values.OrderBy(node => node.Id, StringComparer.Ordinal),
            edges.Values.OrderBy(edge => edge.From, StringComparer.Ordinal)
                .ThenBy(edge => edge.To, StringComparer.Ordinal)
                .ThenBy(edge => edge.Kind));
    }

    private static string Id(BoardIssue issue) => $"{issue.Repository}#{issue.Number}";

    private static Node OnBoardNode(BoardIssue issue, string? status, string id) =>
        new(
            id,
            NodeKind.Issue,
            issue.Title,
            issue.Number,
            issue.Repository,
            issue.Url,
            State(issue.State),
            status,
            OnBoard: true,
            // The node is the board item's issue itself, read whole; its column is one of its
            // properties, so the field named is the issue, not "status".
            Origin.FromGitHub(id, "issue"));

    private static Node OffBoardNode(BoardIssue issue, string referringId, string field) =>
        new(
            Id(issue),
            NodeKind.Issue,
            issue.Title,
            issue.Number,
            issue.Repository,
            issue.Url,
            State(issue.State),
            Status: null,
            OnBoard: false,
            Origin.FromGitHub(referringId, field));

    private static NodeState State(string state) =>
        string.Equals(state, "OPEN", StringComparison.OrdinalIgnoreCase) ? NodeState.Open : NodeState.Closed;

    private static void AddEdge(
        IDictionary<(string From, string To, EdgeKind Kind), Edge> edges,
        string from,
        string to,
        EdgeKind kind,
        string field) =>
        edges.TryAdd((from, to, kind), new Edge(from, to, kind, Origin.FromGitHub(from, field)));
}
