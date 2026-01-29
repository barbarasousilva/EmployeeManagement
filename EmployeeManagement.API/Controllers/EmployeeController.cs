using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.UseCases;
using EmployeeManagement.Domain.Enums;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;


[ApiController]
[Route("api/[controller]")]

public class EmployeesController : ControllerBase
{
    private readonly CreateEmployeeUseCase _createEmployeeUseCase;
    private readonly IEmployeeRepository _repository;

    public EmployeesController(CreateEmployeeUseCase createEmployeeUseCase, IEmployeeRepository repository)
    {
        _createEmployeeUseCase = createEmployeeUseCase;
        _repository = repository;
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

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return NotFound();

        var output = new EmployeeOutput(employee);

        return Ok(output);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _repository.GetAllAsync();

        var output = employees.Select(e => new EmployeeOutput(e));

        return Ok(output);
    }
}