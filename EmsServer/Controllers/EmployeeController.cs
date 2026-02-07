using EmsServer.Interfaces;
using EmsServer.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmsServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly ICrudService<Employee> crud;
        private readonly ICrudService<WorkShift> shiftCrud;
        private readonly ICrudService<Presence> presenceCrud;
        private readonly ICrudService<LogInfo> logCrud;
        public EmployeeController(ICrudService<Employee> crudService, ICrudService<WorkShift> shiftCrud, ICrudService<Presence> presenceCrud, ICrudService<LogInfo> logCrud)
        {
            this.crud = crudService;
            this.shiftCrud = shiftCrud;
            this.presenceCrud = presenceCrud;
            this.logCrud = logCrud;
        }

        [HttpGet("GetEmployeeById/{Id}")]
        public async Task<IActionResult> GetEmployeeById(int Id)
        {
            try
            {
                var emp = await crud.GetByIdAsync(Id);
                if (emp is null)
                {
                    return NotFound("Employee not found");
                }
                return Ok(emp);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("GetAllEmployees")]
        public async Task<IActionResult> GetAllEmployees([FromBody] BaseQuery? Query)
        {
            try
            {
                var emps = await crud.GetAllAsync(Query);
                if (emps is null || !emps.Any())
                {
                    return NotFound("No employees found");
                }

                return Ok(emps);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }
        [HttpPost("GetEmployeesDataGrid")]
        public async Task<IActionResult> GetEmployeesDataGrid([FromBody] BaseQuery? Query)
        {
            try
            {
                var emps = await crud.GetAllAsync(Query);
                if (emps is null || !emps.Any())
                {
                    return NotFound("No employees found");
                }
                DataGridTemplate<Employee> dg = new();
                dg.CurrentItems = emps;
                dg.TotalItems = await crud.GetCount(null);
                return Ok(dg);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }

        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody] Employee emp)
        {
            try
            {
                var createdEmp = await crud.CreateAsync(emp);
                return Ok(createdEmp);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("EditEmployee")]
        public async Task<IActionResult> EditEmployee([FromBody] Employee emp)
        {
            try
            {

                var updatedEmp = await crud.UpdateAsync(emp.Id, emp);
                if (updatedEmp is null)
                {
                    return NotFound("Employee not found");
                }
                return Ok(updatedEmp);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("DeleteEmployee/{Id}")]
        public async Task<IActionResult> DeleteEmployee(int Id)
        {
            try
            {
                var existingEmp = await crud.GetByIdAsync(Id);
                if (existingEmp is null)
                {
                    return NotFound("Employee not found");
                }
                await presenceCrud.DeleteByQuery(presenceCrud.CreateBaseQuery().Where(x => x.EmployeeId == Id));
                await logCrud.DeleteByQuery(logCrud.CreateBaseQuery().Where(x => x.EmployeeId == Id));
                await shiftCrud.DeleteByQuery(shiftCrud.CreateBaseQuery().Where(x => x.EmployeeId == Id));
                await crud.DeleteAsync(Id);
                return Ok("Employee deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("NewShiftPlan")]
        public async Task<IActionResult> NewShiftPlan([FromBody] List<WorkShift> Plans)
        {
            try
            {
                //var pairs = Plans
                //                .Select(ws => new { ws.DayOfTheWeek, ws.EmployeeId })
                //                .ToHashSet();

                if (Plans == null || Plans.Count == 0)
                {
                    return BadRequest("Shift plan is empty");
                }

                foreach (var pl in Plans)
                {
                    pl.Id = null;
                    pl.Employee = null;
                }

                var query = shiftCrud.CreateBaseQuery();
                //query = query.Where(x =>
                //        pairs.Any(p =>
                //            p.DayOfTheWeek == x.DayOfTheWeek &&
                //            p.EmployeeId == x.EmployeeId));
                query = query.Where(x => x.EmployeeId == Plans[0].EmployeeId);
                await shiftCrud.DeleteByQuery(query);

                var plan = await shiftCrud.CreateRangeAsync(Plans);
                if (plan == null)
                {
                    return BadRequest("Failed to create shift plan");
                }
                return Ok("Shift plan created successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetShiftPlans/{employeeId}")]
        public async Task<IActionResult> GetShiftPlans(int employeeId)
        {
            try
            {
                var employee = await crud.GetByIdAsync(employeeId);
                if (employee == null)
                {
                    return NotFound($"Employee with Id {employeeId} was not found");
                }
                var query = shiftCrud.CreateBaseQuery();
                query = query.Where(x => x.EmployeeId == employeeId);
                var Shifts = await shiftCrud.GetByQuery(query);
                if (Shifts == null || !Shifts.Any())
                {
                    return NotFound("No shift plans found for the employee");
                }
                return Ok(Shifts.ToList());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


    }
}