using EmsServer.Models;

namespace EmsServer.Interfaces;

public interface ILogInfoService
{
    Task<IEnumerable<LogInfo>> GetLogsFromFilters(LogFilters filters);
    Task<LogInfo> SetType(LogInfo sentLog);
    Task<Presence> CreatePresence(LogInfo EnterLog, LogInfo? ExitLog);
    Task<IEnumerable<Presence>> GetPresencesFromFilters(LogFilters filters);

}
