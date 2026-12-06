using KnowledgeNetwork.Api.Controllers;
using Shouldly;

namespace KnowledgeNetwork.Graph.UnitTests.Api;

public sealed class StatusControllerTests
{
    [Fact]
    public void Get_Always_ReturnsProjectName()
    {
        new StatusController().Get().Name.ShouldBe("KnowledgeNetwork");
    }
}
