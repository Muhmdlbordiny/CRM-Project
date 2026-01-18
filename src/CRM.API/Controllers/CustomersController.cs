using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Customers;
using CRM.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CRM.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResultDto<CustomerDto>>>> Get([FromQuery] CustomerFilterDto filter)
    {
        var result = await _customerService.GetCustomersAsync(filter);
        return Ok(ApiResponse<PagedResultDto<CustomerDto>>.SuccessResponse(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(Guid id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);
        if (customer == null)
            return NotFound(ApiResponse<CustomerDto>.ErrorResponse("Customer not found"));

        return Ok(ApiResponse<CustomerDto>.SuccessResponse(customer));
    }

    [HttpPost("createcustomer")]
    [Authorize(Roles = "Admin,Manager,Sales")]
    public async Task<ActionResult> Create([FromBody] CreateCustomerDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var id = await _customerService.CreateCustomerAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Manager,Sales")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateCustomerDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var success = await _customerService.UpdateCustomerAsync(id, dto, userId);
        if (!success)
            return NotFound(ApiResponse<object>.ErrorResponse("Customer not found"));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var success = await _customerService.DeleteCustomerAsync(id);
        if (!success)
            return NotFound(ApiResponse<object>.ErrorResponse("Customer not found"));

        return NoContent();
    }
}
