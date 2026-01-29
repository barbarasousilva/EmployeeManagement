using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.UseCases;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly CreateEmployeeUseCase _createEmployeeUseCase;

    public EmployeesController(CreateEmployeeUseCase createEmployeeUseCase)
    {
        _createEmployeeUseCase = createEmployeeUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeInput input)
    {
        try
        {
            // TODO: Token JWT.
            var currentUserRole = ERole.Director;

            var id = await _createEmployeeUseCase.ExecuteAsync(input, currentUserRole);

            return CreatedAtAction(nameof(Create), new { id }, input);
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Ocorreu um erro interno.", details = ex.Message });
        }
    }
}