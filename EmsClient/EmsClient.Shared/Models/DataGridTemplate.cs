namespace EmsClient.Shared.Models;
public class DataGridTemplate<T>
{
    public int TotalItems { get; set; }
    public IEnumerable<T> CurrentItems { get; set; } = Enumerable.Empty<T>();
}
