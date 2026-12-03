using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaibahWebDev.Models;

// Maps to dbo.phones table (Lab 3 - ADO.NET)
// DB columns: Id, username, usernumber
public class phone
{
    [Key]
    [Column("Id")]
    public int id { get; set; }          // kept lowercase to match existing controller/view code

    [Column("username")]
    public string name { get; set; } = string.Empty;

    [Column("usernumber")]
    public string number { get; set; } = string.Empty;
}
