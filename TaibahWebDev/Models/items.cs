using System.ComponentModel.DataAnnotations;

namespace TaibahWebDev.Models;

// Maps to dbo.items table (Lab 7 - Web API & Scaffolding)
// DB columns: Id, description, price, quantity
public class items
{
    [Key]
    public int Id { get; set; }
    public string description { get; set; } = string.Empty;
    public int price { get; set; }
    public int quantity { get; set; }
}
