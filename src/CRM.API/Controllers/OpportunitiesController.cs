using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Opportunities;
using CRM.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class OpportunitiesController : ControllerBase
{
    private readonly IOpportunityService _service;
    private Guid UserId =>
           Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public OpportunitiesController( IOpportunityService opportunityService)
    {
        _service = opportunityService;
    }
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResultDto<OpportunityDto>>>> GetAll(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken cancellationToken = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<OpportunityDto>>.SuccessResponse(result));
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OpportunityDto>>> GetById(
            Guid id,
            CancellationToken cancellationToken)
    {
        var item = await _service.GetByIdAsync(id, cancellationToken);
        if (item == null)
            return NotFound(ApiResponse<OpportunityDto>.ErrorResponse("Opportunity not found"));

        return Ok(ApiResponse<OpportunityDto>.SuccessResponse(item));
    }
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(
    [FromBody] CreateOpportunityDto dto,
    CancellationToken cancellationToken)
    {
        var id = await _service.CreateAsync(dto, UserId, cancellationToken);
        return Ok(ApiResponse<Guid>.SuccessResponse(id, "Opportunity created successfully"));
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        Guid id,
        [FromBody] CreateOpportunityDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _service.UpdateAsync(id, dto, UserId, cancellationToken);
        if (!updated)
            return NotFound(ApiResponse<bool>.ErrorResponse("Opportunity not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Opportunity updated successfully"));
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
            Guid id,
            CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(ApiResponse<bool>.ErrorResponse("Opportunity not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Opportunity deleted successfully"));
    }

    // TODO: Implement IOpportunityService and inject it here
    // Similar structure to CustomersController
}
