using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Tickets;
using CRM.Application.Services;
using CRM.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    private Guid UserId =>
           Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public TicketsController( ITicketService ticketService)
    {
        _service = ticketService;
    }
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResultDto<TicketDto>>>> GetAll(
           [FromQuery] int page = 1,
           [FromQuery] int pageSize = 10,
           CancellationToken cancellationToken = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<TicketDto>>.SuccessResponse(result));
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TicketDto>>> GetById(
            Guid id,
            CancellationToken cancellationToken)
    {
        var ticket = await _service.GetByIdAsync(id, cancellationToken);
        if (ticket == null)
            return NotFound(ApiResponse<TicketDto>.ErrorResponse("Ticket not found"));

        return Ok(ApiResponse<TicketDto>.SuccessResponse(ticket));
    }
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(
            [FromBody] CreateTicketDto dto,
            CancellationToken cancellationToken)
    {
        var id = await _service.CreateAsync(dto, UserId, cancellationToken);
        return Ok(ApiResponse<Guid>.SuccessResponse(id, "Ticket created successfully"));
    }
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(
    Guid id,
    [FromQuery] TicketStatus status,
    CancellationToken cancellationToken)
    {
        var updated = await _service.UpdateStatusAsync(id, status, UserId, cancellationToken);
        if (!updated)
            return NotFound(ApiResponse<bool>.ErrorResponse("Ticket not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Ticket status updated"));
    }
    [HttpPatch("{id}/assign")]
    public async Task<ActionResult<ApiResponse<bool>>> Assign(
        Guid id,
        [FromQuery] Guid assignedUserId,
        CancellationToken cancellationToken)
    {
        var updated = await _service.AssignAsync(id, assignedUserId, UserId, cancellationToken);
        if (!updated)
            return NotFound(ApiResponse<bool>.ErrorResponse("Ticket not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Ticket assigned successfully"));
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
            Guid id,
            CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(ApiResponse<bool>.ErrorResponse("Ticket not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Ticket deleted successfully"));
    }



    // TODO: Implement ITicketService and inject it here
    // Similar structure to CustomersController
}
