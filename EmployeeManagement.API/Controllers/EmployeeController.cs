using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.UseCases;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using EmployeeManagement.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]

public class EmployeesController : ControllerBase
{
    private readonly CreateEmployeeUseCase _createEmployeeUseCase;
    private readonly UpdateEmployeeUseCase _updateEmployeeUseCase;
    private readonly DeleteEmployeeUseCase _deleteEmployeeUseCase;
    private readonly IEmployeeRepository _repository;

    public EmployeesController(CreateEmployeeUseCase createEmployeeUseCase, UpdateEmployeeUseCase updateEmployeeUseCase, DeleteEmployeeUseCase deleteEmployeeUseCase, IEmployeeRepository repository)
    {
        _createEmployeeUseCase = createEmployeeUseCase;
        _updateEmployeeUseCase = updateEmployeeUseCase;
        _deleteEmployeeUseCase = deleteEmployeeUseCase;
        _repository = repository;
    }

    private ERole GetLoggedUserRole()
    {
        var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

        if (roleClaim == null || !Enum.TryParse<ERole>(roleClaim.Value, out var role))
        {
            throw new BusinessException("Token inválido: Permissao não identificada");
        }

        return role;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeInput input)
    {
        try
        {

            var currentUserRole = GetLoggedUserRole();
            var output = await _createEmployeeUseCase.ExecuteAsync(input, currentUserRole);
            return CreatedAtAction(nameof(GetById), new { id = output.Id }, output);
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno ao criar funcionário.", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null) return NotFound();
        return Ok(employee);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _repository.GetAllAsync();
        return Ok(employees);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeInput input)
    {
        try
        {
            if (id != input.Id) return BadRequest(new { message = "O ID da URL difere do ID do corpo da requisição." });

            var currentUserRole = GetLoggedUserRole();

            await _updateEmployeeUseCase.ExecuteAsync(input, currentUserRole);
            return NoContent();
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno ao atualizar.", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var currentUserRole = GetLoggedUserRole();

            await _deleteEmployeeUseCase.ExecuteAsync(id, currentUserRole);
            return NoContent();
        }
        catch (BusinessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro interno ao excluir.", details = ex.Message });
        }
    }
}