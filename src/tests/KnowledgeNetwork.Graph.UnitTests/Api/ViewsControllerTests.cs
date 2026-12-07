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

    [Fact]
    public async Task GetRoadmap_RecordedBoard_ReturnsTheFlowchart()
    {
        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(File.ReadAllText(RecordingPath)));

        var result = await Controller(gh).GetRoadmap(TestContext.Current.CancellationToken);

        var view = result.ShouldBeOfType<OkObjectResult>().Value.ShouldBeOfType<ViewsController.MermaidView>();
        view.Mermaid.ShouldStartWith("flowchart TD\n");
        view.Mermaid.ShouldContain("subgraph KnowledgeNetwork_1[");
        view.Mermaid.ShouldContain("KnowledgeNetwork_2 -->|blocks| KnowledgeNetwork_3");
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
