namespace TaibahWebDev.Models;

public class orderdetail
{
    public int Id { get; set; }
    public string booktitle { get; set; } = string.Empty;
    public string customer { get; set; } = string.Empty;
    public int quantity { get; set; }
}
