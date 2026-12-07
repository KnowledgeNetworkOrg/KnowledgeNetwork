using KnowledgeNetwork.Graph.Model;
using GraphModel = KnowledgeNetwork.Graph.Model.Graph;

namespace KnowledgeNetwork.Graph.Views;

/// <summary>
/// Leaves settled finished work out of a picture. A closed issue is settled when nothing it is
/// linked to, by any link followed either way as far as the links go, is open.
/// </summary>
/// <remarks>
/// So a milestone still in progress keeps its finished cards, which show how far it has got; a
/// finished milestone goes as a whole; a closed card with no links goes. This is a choice of the
/// view, not a fact about the graph, which is why it lives here and the graph keeps every node.
/// </remarks>
public static class FinishedWork
{
    public sealed record Result(GraphModel Graph, int Hidden);

    public static Result WithoutSettled(GraphModel graph)
    {
        var ids = graph.Nodes.Select(node => node.Id).ToHashSet(StringComparer.Ordinal);
        var neighbours = ids.ToDictionary(id => id, _ => new List<string>(), StringComparer.Ordinal);
        foreach (var edge in graph.Edges.Where(edge => ids.Contains(edge.From) && ids.Contains(edge.To)))
        {
            neighbours[edge.From].Add(edge.To);
            neighbours[edge.To].Add(edge.From);
        }

        // Everything reachable from an open issue stays; a walk outward from all open issues at
        // once finds it.
        var kept = new HashSet<string>(StringComparer.Ordinal);
        var waiting = new Queue<string>();
        foreach (var node in graph.Nodes.Where(node => node.State == NodeState.Open && kept.Add(node.Id)))
        {
            waiting.Enqueue(node.Id);
        }

        while (waiting.TryDequeue(out var id))
        {
            foreach (var next in neighbours[id].Where(kept.Add))
            {
                waiting.Enqueue(next);
            }
        }

        var nodes = graph.Nodes.Where(node => kept.Contains(node.Id)).ToArray();
        var edges = graph.Edges.Where(edge => kept.Contains(edge.From) && kept.Contains(edge.To)).ToArray();
        var hidden = graph.Nodes.Select(node => node.Id).Distinct(StringComparer.Ordinal).Count(id => !kept.Contains(id));

        return new Result(new GraphModel(nodes, edges), hidden);
    }
}
