namespace EmsClient.Shared.Interfaces;
public interface ICalendarService
{
    string GetPersianDateToString(DateTime date);
    DateTime GetPersianDateToDate(DateTime date);
}
