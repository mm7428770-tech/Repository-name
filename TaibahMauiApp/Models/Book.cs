namespace TaibahMauiApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int quant { get; set; } = 1;
    public string info { get; set; } = string.Empty;
}
