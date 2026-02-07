using EmsClient.Shared.Models;

namespace EmsClient.Shared.Dtos;

public class WorkShiftDto
{
    public required DaysOfTheWeek DayOfTheWeek { get; set; }
    public TimeSpan? Start { get; set; }
    public TimeSpan? End { get; set; }
    public required int EmployeeId { get; set; }
    public TimeSpan Duration => End.HasValue && Start.HasValue ? End.Value - Start.Value : TimeSpan.Zero;
}
