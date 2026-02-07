using EmsServer.Interfaces;
using EmsServer.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmsServer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LogController : ControllerBase
{
    private readonly ICrudService<LogInfo> crud;

    private readonly ILogInfoService LogInfoService;

    public LogController(ICrudService<LogInfo> crudService, ILogInfoService logInfoService)
    {
        crud = crudService;
        LogInfoService = logInfoService;
    }

    [HttpGet("GetAllLogs")]
    public async Task<IActionResult> GetAllLogs([FromBody] BaseQuery? query)
    {
        try
        {
            var Logs = await crud.GetAllAsync(query);
            if (Logs is null || !Logs.Any())
            {
                return NotFound("No logs found");
            }
            return Ok(Logs);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("GetLogsWithFilter")]
    public async Task<IActionResult> GetLogsWithFilter([FromBody] LogFilters Filters)
    {
        try
        {

            var Logs = await LogInfoService.GetLogsFromFilters(Filters);
            if (Logs is null || !Logs.Any())
            {
                return NotFound("No logs found with the specified filter");
            }
            return Ok(Logs);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("CreateLog")]
    public async Task<IActionResult> CreateLog([FromBody] LogInfo log)
    {
        try
        {
            if (log.EmployeeId == 0) return (BadRequest(new { message = "Employee Id is invalid" }));
            log = await LogInfoService.SetType(log);          
            var createdLog = await crud.CreateAsync(log);
            if (createdLog is null)
            {
                return BadRequest("Log could not be created");
            }
            return Ok(createdLog);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("GetPresencesWithFilter")]
    public async Task<IActionResult> GetPresencesWithFilter([FromBody] LogFilters Filters)
    {
        try
        {
            var Presences = await LogInfoService.GetPresencesFromFilters(Filters);
            if (Presences is null || !Presences.Any())
            {
                return NotFound("No presences found with the specified filter");
            }
            return Ok(Presences);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}





