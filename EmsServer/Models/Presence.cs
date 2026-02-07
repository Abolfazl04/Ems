namespace EmsServer.Models;

public class Presence
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CheckInTime { get; set; }
    public TimeOnly? CheckOutTime { get; set; }
    public virtual Employee? Employee { get; set; }    
    public virtual TimeSpan? Duration
    {
        get
        {
            if (CheckOutTime.HasValue)
            {
                return CheckOutTime.Value - CheckInTime;
            }
            return null;
        }
    }
}
