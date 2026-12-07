using KnowledgeNetwork.Api.Controllers;
using KnowledgeNetwork.Graph.Sources.GitHub;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;

namespace KnowledgeNetwork.Graph.UnitTests.Api;

public sealed class ViewsControllerTests
{
    private static readonly string RecordingPath =
        Path.Combine(AppContext.BaseDirectory, "Recordings", "GitHub", "board-items.json");

    // The recording holds the four milestone-1 cards, open when it was captured, and seven closed
    // archive cards linked to nothing.
    [Fact]
    public async Task GetRoadmap_RecordedBoard_LeavesOutSettledFinishedCards()
    {
        var result = await Controller(Recorded()).GetRoadmap(TestContext.Current.CancellationToken);

        var view = result.ShouldBeOfType<OkObjectResult>().Value.ShouldBeOfType<ViewsController.RoadmapView>();
        view.Mermaid.ShouldStartWith("flowchart TD\n");
        view.Mermaid.ShouldContain("subgraph KnowledgeNetwork_1[");
        view.Mermaid.ShouldContain("KnowledgeNetwork_2 -->|blocks| KnowledgeNetwork_3");
        view.Mermaid.ShouldNotContain("python_era");
        view.Shown.ShouldBe(4);
        view.HiddenFinished.ShouldBe(7);
    }

    [Fact]
    public async Task GetRoadmap_ShowFinished_DrawsEveryCard()
    {
        var result = await Controller(Recorded()).GetRoadmap(TestContext.Current.CancellationToken, showFinished: true);

        var view = result.ShouldBeOfType<OkObjectResult>().Value.ShouldBeOfType<ViewsController.RoadmapView>();
        view.Mermaid.ShouldContain("KnowledgeNetwork_python_era_5[");
        view.Shown.ShouldBe(11);
        view.HiddenFinished.ShouldBe(0);
    }

    private static IGhCliRunner Recorded()
    {
        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(File.ReadAllText(RecordingPath)));
        return gh;
    }

    [Fact]
    public async Task GetRoadmap_GhFails_Returns502WithTheSentence()
    {
        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<string>(new GitHubCliException(
                "GitHub rejected the signed-in account. Run `gh auth login` and try again.",
                "HTTP 401: Bad credentials")));

        var result = await Controller(gh).GetRoadmap(TestContext.Current.CancellationToken);

        var response = result.ShouldBeOfType<ObjectResult>();
        response.StatusCode.ShouldBe(502);
        response.Value.ShouldBeOfType<ApiError>().Error.ShouldContain("gh auth login");
    }

    private static ViewsController Controller(IGhCliRunner gh) =>
        new(
            new BoardReader(gh),
            Options.Create(new BoardOptions { Owner = "KnowledgeNetworkOrg", ProjectNumber = 4 }),
            NullLogger<ViewsController>.Instance);
}
