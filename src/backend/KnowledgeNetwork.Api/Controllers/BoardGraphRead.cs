using KnowledgeNetwork.Graph.Sources.GitHub;
using Microsoft.AspNetCore.Mvc;
using GraphModel = KnowledgeNetwork.Graph.Model.Graph;

namespace KnowledgeNetwork.Api.Controllers;

/// <summary>The answer when the board cannot be read: one sentence a person can act on.</summary>
public sealed record ApiError(string Error);

/// <summary>
/// Reads the configured board into the graph and hands it to <paramref name="answer"/>, or answers
/// with the sentence for what went wrong. Every endpoint that starts from the board goes through
/// here, so they all fail the same way.
/// </summary>
internal static class BoardGraphRead
{
    public static async Task<IActionResult> Answer(
        BoardReader boardReader,
        BoardOptions board,
        ILogger logger,
        Func<GraphModel, IActionResult> answer,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(board.Owner) || board.ProjectNumber <= 0)
        {
            // A missing setting is this server's own fault, not GitHub's, so it is a 500.
            return new ObjectResult(new ApiError(
                "No board is configured. Set Board:Owner and Board:ProjectNumber in appsettings.json."))
            {
                StatusCode = StatusCodes.Status500InternalServerError,
            };
        }

        try
        {
            var items = await boardReader.ReadAsync(board.Owner, board.ProjectNumber, cancellationToken);
            return answer(BoardGraph.From(items));
        }
        catch (GitHubCliException exception)
        {
            // The person gets the sentence; gh's own words go to the log, where the real cause can
            // still be found.
            logger.LogWarning(exception, "Reading the board through gh failed: {Detail}", exception.Detail);
            return new ObjectResult(new ApiError(exception.UserMessage))
            {
                StatusCode = StatusCodes.Status502BadGateway,
            };
        }
    }
}
