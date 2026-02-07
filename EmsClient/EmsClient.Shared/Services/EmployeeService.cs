using EmsClient.Shared.Interfaces;
using EmsClient.Shared.Models;
using System.Net.Http.Json;

namespace EmsClient.Services;

public class EmployeeService : IEmployeeService
{
    private static readonly string BaseUrl = "https://localhost:7099/api/Employee";
    HttpClient Http;
    public EmployeeService()
    {
        Http = new();
    }


    public async Task<Employee?> GetEmployeeAsync(int Id)
    {
        try
        {
            var response = await Http.GetAsync($"{BaseUrl}/GetEmployeeById/{Id}");

            if (!response.IsSuccessStatusCode) return null;

            var emp = await response.Content.ReadFromJsonAsync<Employee>();

            if (emp == null) return null;
            return emp;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<Employee>?> GetEmployeesAsync(BaseQuery? query)
    {
        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/GetAllEmployees", query);

            if (!response.IsSuccessStatusCode) return null;

            var emps = await response.Content.ReadFromJsonAsync<List<Employee>>();

            if (emps == null) return null;
            return emps;
        }
        catch (Exception)
        {

            throw;
        }
    }
    public async Task<Employee?> AddEmployeeAsync(Employee employee)
    {
        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/CreateEmployee", employee);
            if (!response.IsSuccessStatusCode) return null;

            var emp = await response.Content.ReadFromJsonAsync<Employee>();

            if (emp == null) return null;
            return emp;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<Employee?> EditEmployeeAsync(Employee employee)
    {
        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/EditEmployee", employee);
            if (!response.IsSuccessStatusCode) return null;

            var emp = await response.Content.ReadFromJsonAsync<Employee>();

            if (emp == null) return null;
            return emp;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<bool> SaveNewShiftPlan(List<WorkShifts> shifts)
    {
        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/NewShiftPlan", shifts);
            if (!response.IsSuccessStatusCode) return false;
            string errorBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine(errorBody);
            return true;
        }
        catch (Exception)
        {

            throw;
        }
    }
    public async Task<List<WorkShifts>> GetShifts(int employeeId)
    {
        try
        {
            var response = await Http.GetAsync($"{BaseUrl}/GetShiftPlans/{employeeId}");

            if (!response.IsSuccessStatusCode) return null;

            var shifts = await response.Content.ReadFromJsonAsync<List<WorkShifts>>();

            if (shifts == null) return null;
            return shifts;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<DataGridTemplate<Employee>?> GetEmployeesDataGridAsync(BaseQuery? query)
    {
        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/GetEmployeesDataGrid", query);

            if (!response.IsSuccessStatusCode) return null;

            var dg = await response.Content.ReadFromJsonAsync<DataGridTemplate<Employee>>();

            if (dg == null) return null;
            return dg;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<bool> DeleteEmployeeAsync(int Id)
    {
        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/DeleteEmployee/{Id}" , Id);
            if (!response.IsSuccessStatusCode) return false;
        }
        catch (Exception)
        {
            return false;
        }
        return true;
    }
}
