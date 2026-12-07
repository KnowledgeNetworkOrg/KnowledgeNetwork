using System.Text;
using KnowledgeNetwork.Graph.Model;
using GraphModel = KnowledgeNetwork.Graph.Model.Graph;

namespace KnowledgeNetwork.Graph.Views.Mermaid;

/// <summary>
/// Draws the graph as one top-down Mermaid flowchart: an issue with sub-issues is a box around
/// them, a blocker points at what it blocks, and a box's colour is its board column.
/// </summary>
/// <remarks>
/// Everything Mermaid needs — box ids, escaping, class names — is made here, so the model stays
/// free of it (ADR-002 §4). The same graph always gives the same text, in whatever order its
/// nodes and edges arrive.
/// </remarks>
public static class RoadmapFlowchart
{
    private const string Indent = "    ";
    private const string OffBoardClass = "offBoard";
    private const string NoColumnClass = "noColumn";

    // One class per column of board 4, in board order. A column this list does not know is drawn
    // as no column rather than guessed at.
    private static readonly (string Column, string Class, string Style)[] Columns =
    [
        ("Backlog", "backlog", "fill:#f1f5f9,stroke:#64748b,color:#0f172a"),
        ("Ready", "ready", "fill:#dbeafe,stroke:#2563eb,color:#0f172a"),
        ("In progress", "inProgress", "fill:#fef3c7,stroke:#d97706,color:#0f172a"),
        ("In review", "inReview", "fill:#ede9fe,stroke:#7c3aed,color:#0f172a"),
        ("Done", "done", "fill:#dcfce7,stroke:#16a34a,color:#0f172a"),
    ];

    public static string Render(GraphModel graph)
    {
        var nodes = graph.Nodes
            .DistinctBy(node => node.Id)
            .OrderBy(node => node.Number)
            .ThenBy(node => node.Repository, StringComparer.Ordinal)
            .ThenBy(node => node.Id, StringComparer.Ordinal)
            .ToArray();
        var known = nodes.Select(node => node.Id).ToHashSet(StringComparer.Ordinal);
        var boxIds = BoxIds(nodes);

        // A child's parent, and each parent's children in the stable node order.
        var parentOf = graph.Edges
            .Where(edge => edge.Kind == EdgeKind.SubIssueOf && known.Contains(edge.From) && known.Contains(edge.To))
            .GroupBy(edge => edge.From, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(edge => edge.To).Min(StringComparer.Ordinal)!, StringComparer.Ordinal);
        var childrenOf = nodes
            .Where(node => parentOf.ContainsKey(node.Id))
            .GroupBy(node => parentOf[node.Id], StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);

        var text = new StringBuilder();
        text.Append("flowchart TD\n");

        var drawn = new HashSet<string>(StringComparer.Ordinal);
        foreach (var node in nodes.Where(node => !parentOf.ContainsKey(node.Id)))
        {
            Draw(node, 1);
        }

        // A parent cycle has no top; draw what is left at the top level so nothing goes missing.
        foreach (var node in nodes.Where(node => !drawn.Contains(node.Id)))
        {
            Draw(node, 1);
        }

        var arrows = graph.Edges
            .Where(edge => edge.Kind == EdgeKind.BlockedBy && known.Contains(edge.From) && known.Contains(edge.To))
            .Select(edge => (Blocker: boxIds[edge.To], Blocked: boxIds[edge.From]))
            .Distinct()
            .OrderBy(arrow => arrow.Blocker, StringComparer.Ordinal)
            .ThenBy(arrow => arrow.Blocked, StringComparer.Ordinal);
        foreach (var (blocker, blocked) in arrows)
        {
            text.Append(Indent).Append(blocker).Append(" -->|blocks| ").Append(blocked).Append('\n');
        }

        foreach (var (_, className, style) in Columns)
        {
            text.Append(Indent).Append("classDef ").Append(className).Append(' ').Append(style).Append('\n');
        }

        text.Append(Indent).Append("classDef ").Append(NoColumnClass).Append(" fill:#ffffff,stroke:#94a3b8,color:#0f172a\n");
        text.Append(Indent).Append("classDef ").Append(OffBoardClass).Append(" stroke-dasharray:5 5\n");

        var classOrder = Columns.Select(column => column.Class).Append(NoColumnClass).ToArray();
        foreach (var className in classOrder)
        {
            AppendClass(className, nodes.Where(node => ColourClass(node) == className));
        }

        AppendClass(OffBoardClass, nodes.Where(node => !node.OnBoard));

        return text.ToString();

        void Draw(Node node, int depth)
        {
            if (!drawn.Add(node.Id))
            {
                return;
            }

            var indent = string.Concat(Enumerable.Repeat(Indent, depth));
            var label = Label(node);

            if (childrenOf.TryGetValue(node.Id, out var children))
            {
                // The parent is the subgraph itself, so an arrow to the parent lands on its frame.
                text.Append(indent).Append("subgraph ").Append(boxIds[node.Id]).Append("[\"").Append(label).Append("\"]\n");
                foreach (var child in children)
                {
                    Draw(child, depth + 1);
                }

                text.Append(indent).Append("end\n");
            }
            else
            {
                text.Append(indent).Append(boxIds[node.Id]).Append("[\"").Append(label).Append("\"]\n");
            }
        }

        void AppendClass(string className, IEnumerable<Node> members)
        {
            var ids = members.Select(node => boxIds[node.Id]).ToArray();
            if (ids.Length > 0)
            {
                text.Append(Indent).Append("class ").Append(string.Join(',', ids)).Append(' ').Append(className).Append('\n');
            }
        }
    }

    /// <summary>The label inside a box, escaped for Mermaid's quoted-label form.</summary>
    internal static string Label(Node node)
    {
        var label = $"#{node.Number} {node.Title}";
        if (!node.OnBoard)
        {
            label += " (not on the board)";
        }

        return Escape(label);
    }

    /// <summary>
    /// Escapes text for a quoted Mermaid label using Mermaid's own entity codes, so no title can
    /// end the label, start markup or be read as an entity.
    /// </summary>
    internal static string Escape(string text)
    {
        var escaped = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            escaped.Append(character switch
            {
                // Every entity code starts with '#', so a literal one is always escaped too;
                // otherwise a title containing "#quot;" would turn into a quote.
                '#' => "#35;",
                '"' => "#quot;",
                '<' => "#lt;",
                '>' => "#gt;",
                '[' => "#91;",
                ']' => "#93;",
                '|' => "#124;",
                '`' => "#96;",
                '\r' or '\n' or '\t' => " ",
                _ => character.ToString(),
            });
        }

        return escaped.ToString();
    }

    private static string ColourClass(Node node)
    {
        if (node.State == NodeState.Closed)
        {
            return "done";
        }

        foreach (var (column, className, _) in Columns)
        {
            if (string.Equals(column, node.Status, StringComparison.Ordinal))
            {
                return className;
            }
        }

        return NoColumnClass;
    }

    // Box ids read like the issue (KnowledgeNetwork_12) and use only letters, digits and '_', which
    // Mermaid accepts anywhere. Two repositories that clean up to the same name take a suffix in
    // the stable node order, so the ids still do not depend on input order.
    private static Dictionary<string, string> BoxIds(IReadOnlyList<Node> nodes)
    {
        var ids = new Dictionary<string, string>(StringComparer.Ordinal);
        var taken = new HashSet<string>(StringComparer.Ordinal);

        foreach (var node in nodes)
        {
            var repository = node.Repository[(node.Repository.LastIndexOf('/') + 1)..];
            var candidate = Safe($"{repository}_{node.Number}");
            var id = candidate;
            for (var suffix = 2; !taken.Add(id); suffix++)
            {
                id = $"{candidate}_{suffix}";
            }

            ids.Add(node.Id, id);
        }

        return ids;
    }

    private static string Safe(string text)
    {
        var safe = new StringBuilder(text.Length + 2);
        foreach (var character in text)
        {
            safe.Append(char.IsAsciiLetterOrDigit(character) ? character : '_');
        }

        // An id starting with a digit can be misread by Mermaid's parser.
        return char.IsAsciiDigit(safe[0]) ? "n_" + safe : safe.ToString();
    }
}
