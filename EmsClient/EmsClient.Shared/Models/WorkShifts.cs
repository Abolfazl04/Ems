namespace EmsClient.Shared.Models;

public class WorkShifts
{
    public int Id { get; set; }
    public required DaysOfTheWeek DayOfTheWeek { get; set; }
    public required TimeOnly Start { get; set; }
    public required TimeOnly End { get; set; }
    public required int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; }
}

public enum DaysOfTheWeek
{
    Saturday = 1,
    Sunday = 2,
    Monday = 3,
    Tuesday = 4,
    Wednesday = 5,
    Thursday = 6,
    Friday = 7
}