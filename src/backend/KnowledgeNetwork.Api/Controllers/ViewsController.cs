using KnowledgeNetwork.Graph.Sources.GitHub;
using KnowledgeNetwork.Graph.Views.Mermaid;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace KnowledgeNetwork.Api.Controllers;

/// <summary>Pictures of the graph, drawn by the backend; the page only displays them (ADR-002).</summary>
[ApiController]
[Route("api/views")]
public sealed class ViewsController : ControllerBase
{
    public sealed record MermaidView(string Mermaid);

    private readonly BoardReader boardReader;
    private readonly BoardOptions board;
    private readonly ILogger<ViewsController> logger;

    public ViewsController(BoardReader boardReader, IOptions<BoardOptions> board, ILogger<ViewsController> logger)
    {
        this.boardReader = boardReader;
        this.board = board.Value;
        this.logger = logger;
    }

    /// <summary>The board's plan as one Mermaid flowchart.</summary>
    [HttpGet("roadmap")]
    public Task<IActionResult> GetRoadmap(CancellationToken cancellationToken) =>
        BoardGraphRead.Answer(
            boardReader,
            board,
            logger,
            graph => Ok(new MermaidView(RoadmapFlowchart.Render(graph))),
            cancellationToken);
}
