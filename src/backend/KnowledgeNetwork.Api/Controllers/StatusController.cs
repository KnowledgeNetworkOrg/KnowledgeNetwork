using Microsoft.AspNetCore.Mvc;

namespace KnowledgeNetwork.Api.Controllers;

/// <summary>Answers whether the backend is up, so the page can say so instead of failing silently.</summary>
[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    public sealed record Status(string Name);

    [HttpGet]
    public Status Get() => new("KnowledgeNetwork");
}
