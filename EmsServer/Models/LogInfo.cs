namespace EmsServer.Models;

public class LogInfo
{
    public int Id { get; set; }
    public required int EmployeeId { get; set; }
    public required LogAction LogAction { get; set; }
    public required DateTime Timestamp { get; set; }
    public virtual Employee? Employee { get; set; }
}
public enum LogAction
{
    Enter = 1,
    Exit = 0
}
