using KnowledgeNetwork.Graph.Sources.GitHub;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace KnowledgeNetwork.Api.Controllers;

[ApiController]
[Route("api/graph")]
public sealed class GraphController : ControllerBase
{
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
    public Task<IActionResult> Get(CancellationToken cancellationToken) =>
        BoardGraphRead.Answer(boardReader, board, logger, Ok, cancellationToken);
}
