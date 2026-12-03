using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace TaibahWebDev.Models;

public class myorders
{
    public int Id { get; set; }
    public int? custid { get; set; }
    public int? bookid { get; set; }

    [BindProperty, DataType(DataType.Date)]
    public DateTime? buydate { get; set; }
    public int? quantity { get; set; }
}
