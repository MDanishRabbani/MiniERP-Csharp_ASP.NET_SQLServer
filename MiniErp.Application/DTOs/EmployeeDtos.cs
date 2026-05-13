namespace MiniErp.Application.DTOs;

public record EmployeeRequest(string FullName, string Email, string Position, decimal Salary, DateTime HireDate);
