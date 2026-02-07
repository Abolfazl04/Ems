using EmsServer.Data;
using EmsServer.Interfaces;
using EmsServer.Models;
using Microsoft.EntityFrameworkCore;

namespace EmsServer.Services;

public class LogInfoService : ILogInfoService
{
    private readonly AppDbContext db;
    private readonly ICrudService<LogInfo> CrudService;
    private readonly ICrudService<Presence> pCrud;

    public LogInfoService(AppDbContext appDbContext, ICrudService<LogInfo> crudService, ICrudService<Presence> presenceService)
    {
        db = appDbContext;
        pCrud = presenceService;
        CrudService = crudService;
    }
    public async Task<IEnumerable<LogInfo>> GetLogsFromFilters(LogFilters filters)
    {
        if (filters == null)
            return null;
        try
        {
            IQueryable<LogInfo> query = db.Logs.AsQueryable();
            query = query.Where(x => x.EmployeeId == filters.EmployeeId);
            query = query.Where(x => x.Timestamp >= filters.FromDate && x.Timestamp <= filters.ToDate);
            query = query.Include(x => x.Employee);
            return await CrudService.GetByQuery(query);
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<LogInfo> SetType(LogInfo sentLog)
    {
        var LastLog = db.Logs.OrderBy(x => x.Timestamp).Where(x => x.EmployeeId == sentLog.EmployeeId).LastOrDefault();


        if (LastLog == null || LastLog.LogAction == LogAction.Exit)
        {
            sentLog.LogAction = LogAction.Enter;
            return sentLog;
        }
        if (sentLog.Timestamp.Date != LastLog.Timestamp.Date && LastLog.LogAction == LogAction.Enter)
        {
            sentLog.LogAction = LogAction.Enter;
            var presence = await CreatePresence(LastLog, null);
            await pCrud.CreateAsync(presence);
            return sentLog;
        }
        var p = await CreatePresence(LastLog, LastLog);
        await pCrud.CreateAsync(p);
        sentLog.LogAction = LogAction.Exit;
        return sentLog;

    }

    public async Task<Presence> CreatePresence(LogInfo EnterLog, LogInfo? ExitLog)
    {
        Presence presence = new();
        if (ExitLog != null)
        {
            if (EnterLog.Timestamp > ExitLog.Timestamp)
            {
                throw new Exception("The Enter can not be after Exit");
            }
            presence.CheckOutTime = TimeOnly.FromDateTime(ExitLog.Timestamp);
        }
        presence.EmployeeId = EnterLog.EmployeeId;
        presence.Date = DateOnly.FromDateTime(EnterLog.Timestamp);
        presence.CheckInTime = TimeOnly.FromDateTime(EnterLog.Timestamp);


        return presence;
    }

    public async Task<IEnumerable<Presence>> GetPresencesFromFilters(LogFilters filters)
    {
        if (filters == null)
            return null;
        try
        {
            IQueryable<Presence> query = db.Presences.AsQueryable();
            query = query.Where(x => x.EmployeeId == filters.EmployeeId);
            query = query.Where(x => x.Date >= DateOnly.FromDateTime(filters.FromDate) && x.Date <= DateOnly.FromDateTime(filters.ToDate));
            query = query.Include(x => x.Employee);
            return await pCrud.GetByQuery(query);
  
        }
        catch (Exception)
        {

            throw;
        }
    }
}
