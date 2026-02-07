using EmsClient.Shared.Dtos;

namespace EmsClient.Shared.Models;

public class Employee
{
    public Employee()
    {}

    public Employee(EmployeeDto employee)
    {
       this.FirstName = employee.FirstName;
       this.LastName = employee.LastName;
       this.Position = employee.Position;
       this.HireDate = employee.HireDate;
       this.BirthDate = employee.BirthDate;
    }
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public DateOnly? HireDate { get; set; }
    public DateOnly? BirthDate { get; set; }

    public string FullName => this.FirstName + " " + this.LastName;
    public int? Age 
    {
        get
        {
            if (this.BirthDate == null)
                return null;
            return(DateTime.Now.Year - this.BirthDate.Value.Year );

        }
    }
    public override bool Equals(object obj)
    {
        if (obj is Employee other)
        {
            return Id == other.Id;
        }
        return false;
    }
    public override int GetHashCode()
    {
        return Id.GetHashCode();

    }

    public static bool operator ==(Employee left, Employee right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }
    public static bool operator !=(Employee left, Employee right) => !(left == right);


}
