using AutoMapper;
using EmployeeAPI.Data;
using EmployeeAPI.DTOs;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository _repository;
        private readonly IMapper _mapper;

        public EmployeeController(EmployeeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _repository.GetEmployeesAsync();
            var employeesDto = _mapper.Map<IEnumerable<EmployeeDTO>>(employees);
            return Ok(employeesDto);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee employeeDto)
        {
            var employee = _mapper.Map<Employee>(employeeDto);
            var id = await _repository.CreateEmployeesAsync(employee);
            employee.id = id;

            return CreatedAtAction(nameof(GetEmployees), new { id = id }, _mapper.Map<EmployeeDTO>(employee));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeDTO employeeDto)
        {
            var employee = _mapper.Map<Employee>(employeeDto);
            employee.id = id;
            await _repository.UpdateEmployeeAsync(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            await _repository.DeleteEmployeeAsync(id);
            return NoContent();
        }
    }
}