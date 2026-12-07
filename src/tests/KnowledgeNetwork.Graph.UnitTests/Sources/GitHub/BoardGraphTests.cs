using KnowledgeNetwork.Graph.Model;
using KnowledgeNetwork.Graph.Sources.GitHub;
using Shouldly;

namespace KnowledgeNetwork.Graph.UnitTests.Sources.GitHub;

public sealed class BoardGraphTests
{
    private const string Repository = "KnowledgeNetworkOrg/KnowledgeNetwork";

    [Fact]
    public void From_CardHasParent_AddsSubIssueOfEdge()
    {
        var parent = Issue(1);
        var graph = BoardGraph.From(new[] { Card(Issue(2, parent: parent)), Card(parent) });

        var edge = graph.Edges.ShouldHaveSingleItem();
        edge.From.ShouldBe($"{Repository}#2");
        edge.To.ShouldBe($"{Repository}#1");
        edge.Kind.ShouldBe(EdgeKind.SubIssueOf);
    }

    [Fact]
    public void From_CardIsBlocked_AddsBlockedByEdge()
    {
        var blocker = Issue(2);
        var graph = BoardGraph.From(new[]
        {
            Card(blocker),
            Card(Issue(3, blockedBy: new[] { blocker })),
        });

        var edge = graph.Edges.ShouldHaveSingleItem();
        edge.From.ShouldBe($"{Repository}#3");
        edge.To.ShouldBe($"{Repository}#2");
        edge.Kind.ShouldBe(EdgeKind.BlockedBy);
    }

    [Fact]
    public void From_TwoCardsShareOffBoardParent_AddsParentOnce()
    {
        var parent = Issue(1);
        var graph = BoardGraph.From(new[]
        {
            Card(Issue(2, parent: parent)),
            Card(Issue(3, parent: parent)),
        });

        var node = graph.Nodes.Single(candidate => candidate.Id == $"{Repository}#1");
        graph.Nodes.Count(candidate => candidate.Id == node.Id).ShouldBe(1);
        node.OnBoard.ShouldBeFalse();
        node.Status.ShouldBeNull();
    }

    [Fact]
    public void From_ItemContentIsNotIssue_SkipsItem()
    {
        var graph = BoardGraph.From(new[]
        {
            new BoardItem("Backlog", null),
            Card(Issue(2)),
        });

        graph.Nodes.ShouldHaveSingleItem().Id.ShouldBe($"{Repository}#2");
        graph.Edges.ShouldBeEmpty();
    }

    [Fact]
    public void From_CardHasNoColumn_StatusIsNull()
    {
        var graph = BoardGraph.From(new[] { Card(Issue(2), status: null) });

        graph.Nodes.ShouldHaveSingleItem().Status.ShouldBeNull();
    }

    [Fact]
    public void From_SameIssueTwice_AddsOneNode()
    {
        var graph = BoardGraph.From(new[]
        {
            Card(Issue(2), "Backlog"),
            Card(Issue(2), "Done"),
        });

        graph.Nodes.ShouldHaveSingleItem().Status.ShouldBe("Backlog");
    }

    [Fact]
    public void From_Always_EveryNodeAndEdgeCarriesOrigin()
    {
        var offBoardParent = Issue(1);
        var offBoardBlocker = Issue(2);
        var graph = BoardGraph.From(new[]
        {
            Card(Issue(3, parent: offBoardParent, blockedBy: new[] { offBoardBlocker })),
            Card(Issue(4, parent: offBoardParent)),
        });

        graph.Nodes.ShouldAllBe(node => node.Origin.Source == "github");
        graph.Nodes.ShouldAllBe(node => !string.IsNullOrWhiteSpace(node.Origin.Issue));
        graph.Nodes.ShouldAllBe(node => !string.IsNullOrWhiteSpace(node.Origin.Field));
        graph.Edges.ShouldAllBe(edge => edge.Origin.Source == "github");
        graph.Edges.ShouldAllBe(edge => !string.IsNullOrWhiteSpace(edge.Origin.Issue));
        graph.Edges.ShouldAllBe(edge => !string.IsNullOrWhiteSpace(edge.Origin.Field));
    }

    [Theory]
    [InlineData("OPEN", NodeState.Open)]
    [InlineData("CLOSED", NodeState.Closed)]
    public void From_State_BecomesNodeState(string state, NodeState expected)
    {
        var graph = BoardGraph.From(new[] { Card(Issue(2, state: state)) });

        graph.Nodes.ShouldHaveSingleItem().State.ShouldBe(expected);
    }

    private static BoardItem Card(BoardIssue issue, string? status = "Backlog") => new(status, issue);

    private static BoardIssue Issue(
        int number,
        string state = "OPEN",
        BoardIssue? parent = null,
        BoardIssue[]? blockedBy = null) =>
        new(
            number,
            $"Issue {number}",
            $"https://github.com/{Repository}/issues/{number}",
            state,
            Repository,
            parent,
            blockedBy ?? []);
}
