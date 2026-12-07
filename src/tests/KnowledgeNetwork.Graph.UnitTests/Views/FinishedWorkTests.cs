using KnowledgeNetwork.Graph.Model;
using KnowledgeNetwork.Graph.Views;
using Shouldly;
using GraphModel = KnowledgeNetwork.Graph.Model.Graph;

namespace KnowledgeNetwork.Graph.UnitTests.Views;

public sealed class FinishedWorkTests
{
    private const string Repo = "o/r";

    // Each case: the closed issues, the links (child>parent for sub-issue, blocked<blocker for
    // blocked-by), and the issues expected to remain. Issues 1–6 exist in every case.
    [Theory]
    [InlineData("", "", "1 2 3 4 5 6")]                       // nothing finished: nothing hidden
    [InlineData("5 6", "", "1 2 3 4")]                        // closed and linked to nothing: hidden
    [InlineData("2", "2>1", "1 2 3 4 5 6")]                   // finished sub-card of an open parent: kept
    [InlineData("1 2 3", "2>1 3>1", "4 5 6")]                 // finished milestone with finished cards: hidden whole
    [InlineData("2", "3<2", "1 2 3 4 5 6")]                   // finished blocker of open work: kept
    [InlineData("2 3", "3>2 2>1", "1 2 3 4 5 6")]             // finished grandchild of an open card: kept through the chain
    [InlineData("1 2 3 4 5 6", "2>1", "")]                    // everything finished: nothing left
    public void WithoutSettled_Cases_KeepOnlyWorkConnectedToOpenWork(string closed, string links, string expected)
    {
        var closedNumbers = Numbers(closed);
        var nodes = Enumerable.Range(1, 6).Select(number => Issue(number, closedNumbers.Contains(number)));
        var edges = links.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Link);

        var result = FinishedWork.WithoutSettled(new GraphModel(nodes, edges));

        result.Graph.Nodes.Select(node => node.Number).Order().ShouldBe(Numbers(expected).Order());
        result.Hidden.ShouldBe(6 - Numbers(expected).Count);
    }

    [Fact]
    public void WithoutSettled_HiddenIssue_TakesItsLinksWithIt()
    {
        var graph = new GraphModel(
            [Issue(1, closed: true), Issue(2, closed: true), Issue(3, closed: false)],
            [Link("2>1")]);

        var result = FinishedWork.WithoutSettled(graph);

        result.Graph.Edges.ShouldBeEmpty();
        result.Graph.Nodes.Single().Number.ShouldBe(3);
    }

    private static List<int> Numbers(string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

    private static Node Issue(int number, bool closed) =>
        new(
            $"{Repo}#{number}",
            NodeKind.Issue,
            $"Issue {number}",
            number,
            Repo,
            $"https://github.com/{Repo}/issues/{number}",
            closed ? NodeState.Closed : NodeState.Open,
            closed ? "Done" : "Ready",
            OnBoard: true,
            Origin.FromGitHub($"{Repo}#{number}", "issue"));

    private static Edge Link(string link)
    {
        var subIssue = link.Contains('>');
        var parts = link.Split(subIssue ? '>' : '<').Select(int.Parse).ToArray();
        var from = $"{Repo}#{parts[0]}";
        return new Edge(
            from,
            $"{Repo}#{parts[1]}",
            subIssue ? EdgeKind.SubIssueOf : EdgeKind.BlockedBy,
            Origin.FromGitHub(from, subIssue ? "parent" : "blockedBy"));
    }
}
