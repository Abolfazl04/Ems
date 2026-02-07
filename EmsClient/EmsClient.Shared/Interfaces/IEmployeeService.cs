using EmsClient.Shared.Models;

namespace EmsClient.Shared.Interfaces;

public interface IEmployeeService
{
    public Task<List<Employee>?> GetEmployeesAsync(BaseQuery? query);
    public Task<DataGridTemplate<Employee>?> GetEmployeesDataGridAsync(BaseQuery? query);
    public Task<Employee?> GetEmployeeAsync(int Id);
    public Task<Employee?> AddEmployeeAsync(Employee employee);
    public Task<Employee?> EditEmployeeAsync(Employee employee);
    public Task<bool> SaveNewShiftPlan(List<WorkShifts> shifts);
    public Task<List<WorkShifts>> GetShifts(int employeeId);
    public Task<bool> DeleteEmployeeAsync(int Id);

}
