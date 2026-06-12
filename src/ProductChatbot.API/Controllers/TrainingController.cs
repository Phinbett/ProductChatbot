using Microsoft.AspNetCore.Mvc;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Application.Services;

namespace ProductChatbot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
    private readonly ITrainingService _training;

    public TrainingController(ITrainingService training)
    {
        _training = training;
    }

    [HttpPost("feedback")]
    public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackDto dto, CancellationToken ct)
    {
        if (dto.Rating is < 1 or > 5)
            return BadRequest(new { error = "Rating must be between 1 and 5." });

        var id = await _training.SubmitFeedbackAsync(dto, ct);
        return Ok(new { id, message = "Feedback recorded. Thank you!" });
    }

    public record TrainingExampleRequest(string Query, string Intent, string? ExpectedResponse, string? Language);

    [HttpPost("example")]
    public async Task<IActionResult> AddExample([FromBody] TrainingExampleRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Query) || string.IsNullOrWhiteSpace(req.Intent))
            return BadRequest(new { error = "Query and Intent are required." });

        var id = await _training.AddTrainingExampleAsync(req.Query, req.Intent, req.ExpectedResponse, req.Language ?? "en", ct);
        return Ok(new { id, message = "Training example added." });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken ct)
        => Ok(await _training.GetStatsAsync(ct));
}
