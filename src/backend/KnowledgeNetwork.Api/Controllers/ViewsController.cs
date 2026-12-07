using KnowledgeNetwork.Graph.Sources.GitHub;
using KnowledgeNetwork.Graph.Views;
using KnowledgeNetwork.Graph.Views.Mermaid;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace KnowledgeNetwork.Api.Controllers;

/// <summary>Pictures of the graph, drawn by the backend; the page only displays them (ADR-002).</summary>
[ApiController]
[Route("api/views")]
public sealed class ViewsController : ControllerBase
{
    /// <summary>
    /// The diagram, how many cards it shows, and how many finished cards it leaves out, so the
    /// page can say what is missing rather than leave it unexplained.
    /// </summary>
    public sealed record RoadmapView(string Mermaid, int Shown, int HiddenFinished);

    private readonly BoardReader boardReader;
    private readonly BoardOptions board;
    private readonly ILogger<ViewsController> logger;

    public ViewsController(BoardReader boardReader, IOptions<BoardOptions> board, ILogger<ViewsController> logger)
    {
        this.boardReader = boardReader;
        this.board = board.Value;
        this.logger = logger;
    }

    /// <summary>
    /// The board's plan as one Mermaid flowchart. Settled finished work is left out unless
    /// <paramref name="showFinished"/> asks for everything.
    /// </summary>
    [HttpGet("roadmap")]
    public Task<IActionResult> GetRoadmap(
        CancellationToken cancellationToken,
        [FromQuery] bool showFinished = false) =>
        BoardGraphRead.Answer(
            boardReader,
            board,
            logger,
            graph =>
            {
                var (drawn, hidden) = showFinished
                    ? new FinishedWork.Result(graph, 0)
                    : FinishedWork.WithoutSettled(graph);
                return Ok(new RoadmapView(RoadmapFlowchart.Render(drawn), drawn.Nodes.Count, hidden));
            },
            cancellationToken);
}
