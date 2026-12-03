namespace TaibahMauiApp.Models;

public class Appointment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TimeSpan Time { get; set; }
    public DateTime Day { get; set; }
}
