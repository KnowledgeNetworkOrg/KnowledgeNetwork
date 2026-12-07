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
    private readonly ILogger<GraphController> logger;

    public GraphController(BoardReader boardReader, IOptions<BoardOptions> board, ILogger<GraphController> logger)
    {
        this.boardReader = boardReader;
        this.board = board.Value;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(board.Owner) || board.ProjectNumber <= 0)
        {
            // A missing setting is this server's own fault, not GitHub's, so it is a 500.
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new GraphError("No board is configured. Set Board:Owner and Board:ProjectNumber in appsettings.json."));
        }

        try
        {
            var items = await boardReader.ReadAsync(board.Owner, board.ProjectNumber, cancellationToken);
            return Ok(BoardGraph.From(items));
        }
        catch (GitHubCliException exception)
        {
            // The person gets the sentence; gh's own words go to the log, where the real cause can
            // still be found.
            logger.LogWarning(exception, "Reading the board through gh failed: {Detail}", exception.Detail);
            return StatusCode(StatusCodes.Status502BadGateway, new GraphError(exception.UserMessage));
        }
    }
}
