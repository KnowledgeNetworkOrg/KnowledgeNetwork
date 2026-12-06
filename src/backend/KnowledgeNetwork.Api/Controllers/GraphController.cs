using KnowledgeNetwork.Graph.Sources.GitHub;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace KnowledgeNetwork.Api.Controllers;

[ApiController]
[Route("api/graph")]
public sealed class GraphController : ControllerBase
{
    public sealed record GraphError(string Error);

    private readonly BoardReader boardReader;
    private readonly BoardOptions board;

    public GraphController(BoardReader boardReader, IOptions<BoardOptions> board)
    {
        this.boardReader = boardReader;
        this.board = board.Value;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(board.Owner) || board.ProjectNumber <= 0)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new GraphError("No board is configured. Set Board:Owner and Board:ProjectNumber in appsettings.json."));
        }

        try
        {
            var items = await boardReader.ReadAsync(board.Owner, board.ProjectNumber, cancellationToken);
            return Ok(BoardGraph.From(items));
        }
        catch (GitHubCliException exception)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new GraphError(exception.UserMessage));
        }
    }
}
