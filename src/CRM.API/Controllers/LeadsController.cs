using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Leads;
using CRM.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class LeadsController : ControllerBase
{
    private readonly ILeadService _leadService;
    private Guid UserId =>
    Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public LeadsController(ILeadService leadService)
    {
        _leadService = leadService;
    }
    [HttpGet("allleads")]
    public async Task<ActionResult<ApiResponse<PagedResultDto<LeadDto>>>> GetAll(
    [FromQuery] LeadFilterDto filter,
    CancellationToken cancellationToken)
    {
        var result = await _leadService.GetLeadsAsync(filter, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<LeadDto>>.SuccessResponse(result));
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<LeadDto>>> GetById(
    Guid id,
    CancellationToken cancellationToken)
    {
        var lead = await _leadService.GetLeadByIdAsync(id, cancellationToken);
        if (lead == null)
            return NotFound(ApiResponse<LeadDto>.ErrorResponse("Lead not found"));

        return Ok(ApiResponse<LeadDto>.SuccessResponse(lead));
    }
    [HttpPost("createleads")]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(
            [FromBody] CreateLeadDto dto,
            CancellationToken cancellationToken)
    {
        var id = await _leadService.CreateLeadAsync(dto, UserId, cancellationToken);
        return Ok(ApiResponse<Guid>.SuccessResponse(id, "Lead created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
    Guid id,
    [FromBody] UpdateLeadDto dto,
    CancellationToken cancellationToken)
    {
        var updated = await _leadService.UpdateLeadAsync(id, dto, UserId, cancellationToken);
        if (!updated)
            return NotFound(ApiResponse<bool>.ErrorResponse("Lead not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Lead updated successfully"));
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
   Guid id,
   CancellationToken cancellationToken)
    {
        var deleted = await _leadService.DeleteLeadAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(ApiResponse<bool>.ErrorResponse("Lead not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Lead deleted successfully"));
    }

    // TODO: Implement ILeadService and inject it here
    // Similar structure to CustomersController
}
