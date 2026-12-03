using System.ComponentModel.DataAnnotations;

namespace TaibahWebDev.Models;

// Maps to dbo.orderline table (Shopping Cart order lines)
// DB columns: id, itemname, itemquant, itemprice, orderid
public class orderline
{
    [Key]
    public int id { get; set; }
    public int orderid { get; set; }
    public string itemname { get; set; } = string.Empty;
    public int itemquant { get; set; }
    public decimal itemprice { get; set; }  // DECIMAL(5,1) in DB
}
