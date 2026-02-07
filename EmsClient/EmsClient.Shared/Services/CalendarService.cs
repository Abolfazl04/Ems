using EmsClient.Shared.Interfaces;
using System.Globalization;

namespace EmsClient.Shared.Services;
public class CalendarService : ICalendarService
{
    PersianCalendar pc;
    public CalendarService()
    {
        pc = new();
    }

    public string GetPersianDateToString(DateTime date)
    {
        int year = pc.GetYear(date);
        int month = pc.GetMonth(date);
        int day = pc.GetDayOfMonth(date);
        return $"{year:0000}/{month:00}/{day:00}";
    }
    public DateTime GetPersianDateToDate(DateTime date)
    {
        int year = pc.GetYear(date);
        int month = pc.GetMonth(date);
        int day = pc.GetDayOfMonth(date);
        return new DateTime(year, month, day,date.Hour,date.Minute,date.Second);
    }

}
