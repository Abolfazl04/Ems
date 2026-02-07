using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmsClient.Shared.Models;

public class Presence
{
    public int Id { get; set; }
    public required int EmployeeId { get; set; }
    public required DateOnly Date { get; set; }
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

