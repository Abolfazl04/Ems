using EmsClient.Shared.Interfaces;
using EmsClient.Shared.Models;
using MudBlazor.Charts;
using System.Net.Http.Json;

namespace EmsClient.Shared.Services;

public class LogService : ILogService
{
    private static readonly string BaseUrl = "https://localhost:7099/api/Log";
    HttpClient Http;
    public LogService()
    {
        Http = new();
    }
    public async Task<List<LogInfo>> GetLogs(LogFilters Filters)
    {

        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/GetLogsWithFilter", Filters);

            if (!response.IsSuccessStatusCode) return null;

            var logs = await response.Content.ReadFromJsonAsync<IEnumerable<LogInfo>>();

            if (logs == null) return null;
            return logs.ToList();
        }
        catch (Exception)
        {

            throw;
        }

    }

    public async Task<LogInfo> RegisterLog(LogInfo log)
    {
        var response = await Http.PostAsJsonAsync($"{BaseUrl}/CreateLog", log);
        if (!response.IsSuccessStatusCode) return null;

        var Log = await response.Content.ReadFromJsonAsync<LogInfo>();
        return Log;
    }

    public async Task<List<Presence>> GetPresences(LogFilters Filters)
    {

        try
        {
            var response = await Http.PostAsJsonAsync($"{BaseUrl}/GetPresencesWithFilter", Filters);

            if (!response.IsSuccessStatusCode) return null;

            var presences = await response.Content.ReadFromJsonAsync<IEnumerable<Presence>>();

            if (presences == null) return null;
            return presences.ToList();
        }
        catch (Exception)
        {

            throw;
        }

    }
}
