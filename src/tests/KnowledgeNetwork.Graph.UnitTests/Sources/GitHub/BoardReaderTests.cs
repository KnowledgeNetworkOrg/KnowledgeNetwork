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

        items.Count.ShouldBe(4);

        var second = items.Single(item => item.Issue?.Number == 2);
        second.Status.ShouldBe("In progress");
        second.Issue!.Repository.ShouldBe("KnowledgeNetworkOrg/KnowledgeNetwork");
        second.Issue.Parent!.Number.ShouldBe(1);

        var fourth = items.Single(item => item.Issue?.Number == 4);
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
