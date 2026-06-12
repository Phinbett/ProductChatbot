using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Application.Services;
using ProductChatbot.Infrastructure.Data;

namespace ProductChatbot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly IValidator<ChatRequest> _validator;
    private readonly AppDbContext _context;

    public ChatController(IChatService chatService, IValidator<ChatRequest> validator, AppDbContext context)
    {
        _chatService = chatService;
        _validator = validator;
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Post([FromBody] ChatRequest request, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));

        var response = await _chatService.ProcessAsync(request, ct);
        return Ok(response);
    }

    [HttpGet("conversations/{id:guid}")]
    public async Task<IActionResult> GetConversation(Guid id, CancellationToken ct)
    {
        var conversation = await _context.Conversations
            .Include(c => c.Messages.OrderBy(m => m.CreatedAt))
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (conversation == null) return NotFound();

        return Ok(new
        {
            conversation.Id,
            conversation.UserIdentifier,
            conversation.DetectedLanguage,
            conversation.Status,
            conversation.StartedAt,
            conversation.LastActiveAt,
            Messages = conversation.Messages.Select(m => new
            {
                m.Id,
                m.Role,
                m.Content,
                m.OriginalLanguage,
                m.TranslatedContent,
                m.CreatedAt,
                m.ResponseTimeMs
            })
        });
    }
}
