using KnowledgeNetwork.Graph.Model;
using KnowledgeNetwork.Graph.Views.Mermaid;
using Shouldly;
using GraphModel = KnowledgeNetwork.Graph.Model.Graph;

namespace KnowledgeNetwork.Graph.UnitTests.Views.Mermaid;

public sealed class RoadmapFlowchartTests
{
    private const string Repo = "KnowledgeNetworkOrg/KnowledgeNetwork";

    [Fact]
    public void Render_SmallBoard_MatchesSnapshot()
    {
        // Every rule at once: a parent two levels deep, an arrow between cards, an arrow to a
        // parent's frame, each column, no column, a closed card, a card off the board, a title
        // that needs escaping, and a second repository whose name needs cleaning.
        var text = RoadmapFlowchart.Render(SmallBoard());

        text.ShouldMatchApproved(builder => builder.NoDiff());
    }

    [Fact]
    public void Render_SameGraphInAnotherOrder_GivesTheSameText()
    {
        var graph = SmallBoard();
        var shuffled = new GraphModel(graph.Nodes.Reverse(), graph.Edges.Reverse());

        RoadmapFlowchart.Render(shuffled).ShouldBe(RoadmapFlowchart.Render(graph));
    }

    [Theory]
    [InlineData("Say \"hi\"", "#35;1 Say #quot;hi#quot;")]
    [InlineData("a [b] c", "#35;1 a #91;b#93; c")]
    [InlineData("issue #2", "#35;1 issue #35;2")]
    [InlineData("<b>bold</b>", "#35;1 #lt;b#gt;bold#lt;/b#gt;")]
    [InlineData("left | right", "#35;1 left #124; right")]
    [InlineData("already #quot; coded", "#35;1 already #35;quot; coded")]
    [InlineData("`code`", "#35;1 #96;code#96;")]
    [InlineData("two\nlines", "#35;1 two lines")]
    public void Label_AwkwardTitle_IsEscaped(string title, string expected)
    {
        RoadmapFlowchart.Label(Issue(1, title, "Ready")).ShouldBe(expected);
    }

    [Fact]
    public void Label_OffBoard_SaysSo()
    {
        var node = Issue(7, "Elsewhere", status: null) with { OnBoard = false };

        RoadmapFlowchart.Label(node).ShouldBe("#35;7 Elsewhere (not on the board)");
    }

    private static GraphModel SmallBoard()
    {
        Node[] nodes =
        [
            Issue(1, "Milestone", "Backlog"),
            Issue(2, "Read the board", "In review"),
            Issue(3, "Draw it", "In progress"),
            Issue(4, "Show it", "Ready"),
            Issue(5, "Sub-step of 4", status: null),
            Issue(6, "Finished long ago", "Backlog") with { State = NodeState.Closed },
            Issue(7, "Elsewhere", status: null) with { OnBoard = false },
            Issue(8, "Odd \"title\" <with> [marks] | and #", "Done"),
            Issue(9, "From the archive", "Done", "KnowledgeNetworkOrg/KnowledgeNetwork-python-era") with { State = NodeState.Closed },
        ];

        Edge[] edges =
        [
            SubIssue(2, 1),
            SubIssue(3, 1),
            SubIssue(4, 1),
            SubIssue(5, 4),
            Blocked(3, 2),
            Blocked(4, 3),
            Blocked(8, 1),
            Blocked(2, 7),
        ];

        return new GraphModel(nodes, edges);
    }

    private static Node Issue(int number, string title, string? status, string repository = Repo) =>
        new(
            $"{repository}#{number}",
            NodeKind.Issue,
            title,
            number,
            repository,
            $"https://github.com/{repository}/issues/{number}",
            NodeState.Open,
            status,
            OnBoard: true,
            Origin.FromGitHub($"{repository}#{number}", "issue"));

    private static Edge SubIssue(int child, int parent) =>
        new($"{Repo}#{child}", $"{Repo}#{parent}", EdgeKind.SubIssueOf, Origin.FromGitHub($"{Repo}#{child}", "parent"));

    private static Edge Blocked(int blocked, int blocker) =>
        new($"{Repo}#{blocked}", $"{Repo}#{blocker}", EdgeKind.BlockedBy, Origin.FromGitHub($"{Repo}#{blocked}", "blockedBy"));
}
