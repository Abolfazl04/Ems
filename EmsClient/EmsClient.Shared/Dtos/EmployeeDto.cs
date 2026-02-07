using EmsClient.Shared.Models;
namespace EmsClient.Shared.Dtos;

public class EmployeeDto
{
    public EmployeeDto() { }
    public EmployeeDto(Employee employee)
    {
        this.FirstName = employee.FirstName;
        this.LastName = employee.LastName;
        this.Position = employee.Position;
        this.HireDate = employee.HireDate;
        this.BirthDate = employee.BirthDate;
    }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public DateOnly? HireDate { get; set; }
    public DateOnly? BirthDate { get; set; }
}
