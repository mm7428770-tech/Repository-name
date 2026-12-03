using System.ComponentModel.DataAnnotations;

namespace TaibahWebDev.Models;

// Maps to dbo.accounts table (Slide: Breaking Large Entity)
public class accounts
{
    [Key]
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public string pass { get; set; } = string.Empty;
    public string role { get; set; } = string.Empty;
}
