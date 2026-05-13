using MiniErp.Application.Abstractions;
using MiniErp.Application.DTOs;
using MiniErp.Domain.Entities;

namespace MiniErp.Application.Services;

public class EmployeeService
{
    private readonly IRepository<Employee> _employeeRepository;

    public EmployeeService(IRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _employeeRepository.GetAllAsync(cancellationToken);

    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _employeeRepository.GetByIdAsync(id, cancellationToken);

    public async Task<Employee> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            Position = request.Position,
            Salary = request.Salary,
            HireDate = request.HireDate
        };

        await _employeeRepository.AddAsync(employee, cancellationToken);
        return employee;
    }

    public async Task<bool> UpdateAsync(Guid id, EmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return false;
        }

        employee.FullName = request.FullName;
        employee.Email = request.Email;
        employee.Position = request.Position;
        employee.Salary = request.Salary;
        employee.HireDate = request.HireDate;

        await _employeeRepository.UpdateAsync(employee, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return false;
        }

        await _employeeRepository.DeleteAsync(employee, cancellationToken);
        return true;
    }
}
