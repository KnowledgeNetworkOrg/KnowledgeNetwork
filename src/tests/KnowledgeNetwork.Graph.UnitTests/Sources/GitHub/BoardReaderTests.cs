using System.Text.Json.Nodes;
using KnowledgeNetwork.Graph.Sources.GitHub;
using NSubstitute;
using Shouldly;

namespace KnowledgeNetwork.Graph.UnitTests.Sources.GitHub;

public sealed class BoardReaderTests
{
    private static readonly string RecordingPath =
        Path.Combine(AppContext.BaseDirectory, "Recordings", "GitHub", "board-items.json");

    [Fact]
    public async Task ReadAsync_RecordedBoard_ReadsCardsWithStatusParentAndBlockers()
    {
        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(File.ReadAllText(RecordingPath)));

        var items = await new BoardReader(gh).ReadAsync(
            "KnowledgeNetworkOrg",
            4,
            TestContext.Current.CancellationToken);

        // Board 4 as captured with gh on 2026-12-06: the four milestone-1 cards and seven closed
        // cards left over from the archived Python era.
        items.Count.ShouldBe(11);

        var archived = items.Single(item => item.Issue?.Number == 5);
        archived.Issue!.Repository.ShouldBe("KnowledgeNetworkOrg/KnowledgeNetwork-python-era");
        archived.Issue.State.ShouldBe("CLOSED");
        archived.Status.ShouldBe("Done");

        var second = items.Single(item => item.Issue?.Number == 2 && item.Issue.Repository == "KnowledgeNetworkOrg/KnowledgeNetwork");
        second.Status.ShouldBe("In review");
        second.Issue!.Repository.ShouldBe("KnowledgeNetworkOrg/KnowledgeNetwork");
        second.Issue.Parent!.Number.ShouldBe(1);

        var fourth = items.Single(item => item.Issue?.Number == 4 && item.Issue.Repository == "KnowledgeNetworkOrg/KnowledgeNetwork");
        fourth.Status.ShouldBe("Backlog");
        fourth.Issue!.Parent!.Number.ShouldBe(1);
        fourth.Issue.BlockedBy.Single().Number.ShouldBe(3);
    }

    [Fact]
    public async Task ReadAsync_AnswerHasTwoPages_ReadsEveryPage()
    {
        var recording = File.ReadAllText(RecordingPath);
        var first = Page(recording, true, "cursor-1", 1, 2);
        var second = Page(recording, false, null, 3, 4);

        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(first), Task.FromResult(second));

        var items = await new BoardReader(gh).ReadAsync(
            "KnowledgeNetworkOrg",
            4,
            TestContext.Current.CancellationToken);

        items.Select(item => item.Issue!.Number).ShouldBe(new[] { 1, 2, 3, 4 });
        await gh.Received(2).RunAsync(
            Arg.Any<IReadOnlyList<string>>(),
            Arg.Any<CancellationToken>());
        await gh.Received(1).RunAsync(
            Arg.Is<IReadOnlyList<string>>(arguments => arguments.Any(argument => argument == "after=cursor-1")),
            Arg.Any<CancellationToken>());
    }

    // The real board holds only issues, each in a column, so the other shapes GitHub can send are
    // written here by hand in the same form as the recording.
    [Theory]
    [InlineData("""{ "__typename": "DraftIssue" }""")]
    [InlineData("""{ "__typename": "PullRequest" }""")]
    [InlineData("null")]
    public async Task ReadAsync_ItemIsNotAnIssue_ReadsItWithoutAnIssue(string content)
    {
        var gh = Answering(Board($$"""{ "fieldValues": { "nodes": [ { "name": "Ready", "field": { "name": "Status" } } ] }, "content": {{content}} }"""));

        var items = await new BoardReader(gh).ReadAsync("KnowledgeNetworkOrg", 4, TestContext.Current.CancellationToken);

        items.Single().Issue.ShouldBeNull();
    }

    [Fact]
    public async Task ReadAsync_CardHasNoColumn_StatusIsNull()
    {
        var gh = Answering(Board("""
            { "fieldValues": { "nodes": [ {}, {} ] },
              "content": { "__typename": "Issue", "number": 9, "title": "t", "url": "u", "state": "OPEN",
                           "repository": { "nameWithOwner": "o/r" }, "parent": null, "blockedBy": { "nodes": [] } } }
            """));

        var items = await new BoardReader(gh).ReadAsync("KnowledgeNetworkOrg", 4, TestContext.Current.CancellationToken);

        items.Single().Status.ShouldBeNull();
        items.Single().Issue!.Number.ShouldBe(9);
    }

    private static IGhCliRunner Answering(string json)
    {
        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult(json));
        return gh;
    }

    private static string Board(string item) => $$"""
        { "data": { "repositoryOwner": { "projectV2": { "items": {
            "pageInfo": { "hasNextPage": false, "endCursor": "c" },
            "nodes": [ {{item}} ] } } } } }
        """;

    private static string Page(string recording, bool hasNextPage, string? endCursor, params int[] numbers)
    {
        var items = JsonNode.Parse(recording)!["data"]!["repositoryOwner"]!["projectV2"]!["items"]!;
        var selected = items["nodes"]!.AsArray()
            .Where(node => node?["content"]?["number"]?.GetValue<int>() is int number && numbers.Contains(number))
            .Select(node => node!.DeepClone())
            .ToArray();

        return new JsonObject
        {
            ["data"] = new JsonObject
            {
                ["repositoryOwner"] = new JsonObject
                {
                    ["projectV2"] = new JsonObject
                    {
                        ["items"] = new JsonObject
                        {
                            ["pageInfo"] = new JsonObject
                            {
                                ["hasNextPage"] = hasNextPage,
                                ["endCursor"] = endCursor,
                            },
                            ["nodes"] = new JsonArray(selected),
                        },
                    },
                },
            },
        }.ToJsonString();
    }
}
