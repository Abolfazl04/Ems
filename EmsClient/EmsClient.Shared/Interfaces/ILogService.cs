using EmsClient.Shared.Models;

namespace EmsClient.Shared.Interfaces;

public interface ILogService
{
    public Task<List<LogInfo>> GetLogs(LogFilters Filters);
    public Task<LogInfo> RegisterLog(LogInfo log);
    public Task<List<Presence>> GetPresences(LogFilters Filters);


}
