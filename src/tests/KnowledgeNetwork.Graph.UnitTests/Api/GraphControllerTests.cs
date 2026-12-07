using System.Text.Json;
using KnowledgeNetwork.Api.Controllers;
using KnowledgeNetwork.Graph.Sources.GitHub;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;

namespace KnowledgeNetwork.Graph.UnitTests.Api;

public sealed class GraphControllerTests
{
    [Fact]
    public async Task Get_GhFails_Returns502WithActionableSentence()
    {
        var gh = Substitute.For<IGhCliRunner>();
        gh.RunAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<string>(new GitHubCliException(
                "GitHub rejected the signed-in account. Run `gh auth login` and try again.",
                "HTTP 401: Bad credentials")));

        var controller = new GraphController(
            new BoardReader(gh),
            Options.Create(new BoardOptions { Owner = "KnowledgeNetworkOrg", ProjectNumber = 4 }),
            NullLogger<GraphController>.Instance);

        var result = await controller.Get(TestContext.Current.CancellationToken);

        var response = result.ShouldBeOfType<ObjectResult>();
        response.StatusCode.ShouldBe(502);
        var error = response.Value.ShouldBeOfType<GraphController.GraphError>();
        error.Error.ShouldContain("gh auth login");

        var body = JsonSerializer.Serialize(response.Value);
        body.ShouldNotContain("Bad credentials");
        body.ShouldNotContain("HTTP 401");
    }

    [Fact]
    public async Task Get_BoardNotConfigured_Returns500WithActionableSentence()
    {
        var gh = Substitute.For<IGhCliRunner>();

        var controller = new GraphController(
            new BoardReader(gh),
            Options.Create(new BoardOptions()),
            NullLogger<GraphController>.Instance);

        var result = await controller.Get(TestContext.Current.CancellationToken);

        var response = result.ShouldBeOfType<ObjectResult>();
        response.StatusCode.ShouldBe(500);
        var error = response.Value.ShouldBeOfType<GraphController.GraphError>();
        error.Error.ShouldContain("Board:Owner");
    }
}
