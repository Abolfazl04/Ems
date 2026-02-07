namespace EmsServer.Models;

public class EmployeeSetting
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public IncomeType IncomeType { get; set; }
    public float? HourlyRate { get; set; }
    public float? MonthlyRate { get; set; }
    public float? HolidayHourlyRate { get; set; }
    public float? ExtraHourlyRate { get; set; }
    public int? MaxAbsenceAllowed {  get; set; }
    public bool? Deleted { get; set; }

}
public enum IncomeType
{
    Hourly = 0,
    Monthly = 1,
}