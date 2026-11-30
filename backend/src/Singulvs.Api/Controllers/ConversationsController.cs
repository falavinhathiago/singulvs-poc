using Microsoft.AspNetCore.Mvc;
using Singulvs.Api.Contracts;
using Singulvs.Api.Infrastructure;
using Singulvs.Application.Abstractions;
using Singulvs.Application.Common;
using Singulvs.Application.Conversations.Dtos;
using Singulvs.Application.Conversations.UseCases;

namespace Singulvs.Api.Controllers;

/// <summary>
/// Controller "magro": apenas traduz HTTP para casos de uso. Cada ação recebe somente
/// o caso de uso de que precisa (Interface Segregation / Dependency Inversion).
/// </summary>
[ApiController]
[Route("api/conversations")]
[Produces("application/json")]
public sealed class ConversationsController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ConversationDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Start(
        [FromServices] IUseCase<Unit, ConversationDto> useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(Unit.Value, cancellationToken);
        return result.ToActionResult(this, dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ConversationSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromServices] IUseCase<Unit, IReadOnlyList<ConversationSummaryDto>> useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(Unit.Value, cancellationToken);
        return result.ToActionResult(this, Ok);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ConversationDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id, [FromServices] IUseCase<Guid, ConversationDto> useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(id, cancellationToken);
        return result.ToActionResult(this, Ok);
    }

    [HttpPost("{id:guid}/messages")]
    [ProducesResponseType<SendMessageResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendMessage(
        Guid id, [FromBody] SendMessageRequest request,
        [FromServices] IUseCase<SendMessageInput, SendMessageResultDto> useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(new SendMessageInput(id, request.Text, request.InputMode), cancellationToken);
        return result.ToActionResult(this, Ok);
    }

    [HttpGet("{id:guid}/messages/{messageId:guid}/export/xlsx")]
    [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportToExcel(
        Guid id, Guid messageId, [FromServices] IUseCase<ExportTableInput, ExportedFile> useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(new ExportTableInput(id, messageId), cancellationToken);
        return result.ToActionResult(this, file => File(file.Content, file.ContentType, file.FileName));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Archive(
        Guid id, [FromServices] IUseCase<Guid, Unit> useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(id, cancellationToken);
        return result.ToActionResult(this, _ => NoContent());
    }
}
