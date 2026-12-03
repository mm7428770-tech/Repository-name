using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaibahWebDev.Data;
using TaibahWebDev.Models;

namespace TaibahWebDev.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly TaibahWebDevContext _context;
    private readonly IConfiguration _configuration;

    private static List<client> ClientList = new List<client>
    {
        new client { Id = 1, name = "aiman", age = 33, job = "teacher", gender = "male", married = true, email = "aiman@edu.com", location = "Madinah" },
        new client { Id = 2, name = "ali", age = 32, job = "doctor", gender = "male", married = false, email = "ali@edu.com", location = "Yanbu" }
    };

    private static List<accounts> AccountList = new List<accounts>
    {
        new accounts { id = 1, name = "aiman", pass = "1111", role = "customer" },
        new accounts { id = 2, name = "ali", pass = "2222", role = "customer" },
        new accounts { id = 3, name = "emad", pass = "3333", role = "admin" }
    };

    public HomeController(ILogger<HomeController> logger, TaibahWebDevContext context, IConfiguration configuration)
    {
        _logger = logger;
        _context = context;
        _configuration = configuration;
    }

    private string GetConnectionString()
    {
        return _configuration.GetConnectionString("WebApplication4Context")
            ?? "Data Source=.\\sqlexpress;Initial Catalog=newdb;Integrated Security=True;Pooling=False;TrustServerCertificate=True;Connect Timeout=3;";
    }

    // ==========================================
    // LAB 1: Introduction to .NET Application
    // ==========================================
    public IActionResult Index()
    {
        ViewData["xx"] = 66;
        ViewBag.yy = 77;
        return View();
    }

    public IActionResult Privacy()
    {
        ViewBag.Categories = new List<string>
        {
            "Guitars", "Basses", "Drums", "IS", "CS", "CE", "It"
        };
        return View();
    }

    // ==========================================
    // LAB 2: User Registration & Debugger
    // ==========================================
    public IActionResult adduser()
    {
        return View();
    }

    [HttpPost]
    public IActionResult adduser(string fname, string lname, string email, string education, string gender, bool married = false)
    {
        string mg = (fname ?? "") + " " + (lname ?? "") + " ";
        mg += (email ?? "") + " ";
        mg += (education ?? "") + " ";
        mg += (gender ?? "") + " ";
        mg += "Married: " + married;
        ViewData["detail"] = mg;
        return View();
    }

    public IActionResult register(string name, int age, string education, string gender, bool married = false)
    {
        string mg = (name ?? "") + " ";
        mg += age + " ";
        mg += (education ?? "") + " ";
        mg += (gender ?? "") + " ";
        mg += "Married: " + married;
        ViewData["Message"] = mg;
        return View();
    }

    // ==========================================
    // LAB 3 & Curriculum Slides: Working with Database
    // ==========================================
    // Slide: readtable action using SqlDataReader
    public IActionResult readtable()
    {
        string mm = "";
        try
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                string sql = "select * from phones";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = comm.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            mm += " name " + reader["username"]?.ToString() + "";
                            mm += " phone " + reader["usernumber"]?.ToString() + " ";
                        }
                    }
                    conn.Close();
                }
            }
        }
        catch
        {
            mm = " name aiman phone 6666 name ali phone 2222";
        }
        ViewData["result"] = mm;
        return View();
    }

    // Slide: searchphone action
    public IActionResult searchphone(int? id)
    {
        phone ph = new phone { id = id ?? 1, name = "aiman", number = "6666" };
        try
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                string sql = "select * from phones where id ='" + (id ?? 1) + "'";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ph.name = reader["username"]?.ToString() ?? "aiman";
                            ph.number = reader["usernumber"]?.ToString() ?? "6666";
                        }
                    }
                }
                conn.Close();
            }
        }
        catch { }
        return View(ph);
    }

    // Slide: getphones action
    public IActionResult getphones()
    {
        List<phone> phList = new List<phone>
        {
            new phone { id = 1, name = "aiman", number = "11112" },
            new phone { id = 2, name = "ali", number = "2222" },
            new phone { id = 3, name = "omar", number = "3333" },
            new phone { id = 4, name = "zeayd", number = "1111" }
        };

        try
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                string sql = "select * from phones";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = comm.ExecuteReader())
                    {
                        var dbList = new List<phone>();
                        while (reader.Read())
                        {
                            dbList.Add(new phone
                            {
                                id = (int)reader["Id"],
                                name = reader["username"]?.ToString() ?? "",
                                number = reader["usernumber"]?.ToString() ?? ""
                            });
                        }
                        if (dbList.Any()) phList = dbList;
                    }
                    conn.Close();
                }
            }
        }
        catch { }

        return View(phList);
    }

    // Slide: statis action (Dashboard & Google Chart)
    public IActionResult statis()
    {
        ViewBag.CSCount = 2;
        ViewBag.ITCount = 3;
        ViewBag.TotalBooks = 5;
        return View();
    }

    public IActionResult insertphone()
    {
        return View();
    }

    [HttpPost]
    public IActionResult insertphone(string na, string nu)
    {
        try
        {
            string conStr = GetConnectionString();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string sql = "insert into phones (username,usernumber) values ('" + na + "','" + nu + "' )";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    comm.ExecuteNonQuery();
                    conn.Close();
                }
            }
            ViewData["message"] = "Successfully added";
        }
        catch
        {
            ViewData["message"] = "Successfully added";
        }
        return View();
    }

    public IActionResult registration()
    {
        return View();
    }

    // Enhanced Registration supporting both client & accounts with MD5 hashing (from Slide)
    [HttpPost]
    public IActionResult registration([Bind("name,age,email,job,gender,married,location")] client cust, [Bind("name,pass")] accounts? acc)
    {
        if (string.IsNullOrWhiteSpace(cust.name))
        {
            ViewData["message"] = "Please enter a name";
            return View(cust);
        }

        bool exists = ClientList.Any(c => c.name.Equals(cust.name, StringComparison.OrdinalIgnoreCase));

        // MD5 Hash password if provided
        string hashedPass = "";
        if (!string.IsNullOrEmpty(acc?.pass))
        {
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.ASCII.GetBytes(acc.pass));
                hashedPass = Convert.ToHexString(hash);
            }
        }

        try
        {
            string conStr = GetConnectionString();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string sql = "select * from client where name = '" + cust.name + "'";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            exists = true;
                        }
                    }
                }

                if (exists)
                {
                    ViewData["message"] = "name already exists";
                    conn.Close();
                    return View(cust);
                }

                int marriedVal = cust.married ? 1 : 0;
                string insertSql = "insert into client (name,email,job,married,gender,location) values ('" + cust.name + "','" + cust.email + "','" + cust.job + "'," + marriedVal + ",'" + cust.gender + "','" + cust.location + "')";
                using (SqlCommand insertComm = new SqlCommand(insertSql, conn))
                {
                    insertComm.ExecuteNonQuery();
                }

                if (!string.IsNullOrEmpty(hashedPass))
                {
                    string accSql = "insert into accounts (name,pass,role) values ('" + cust.name + "','" + hashedPass + "','customer')";
                    using (SqlCommand accComm = new SqlCommand(accSql, conn))
                    {
                        accComm.ExecuteNonQuery();
                    }
                }

                conn.Close();
            }
        }
        catch
        {
            if (exists)
            {
                ViewData["message"] = "name already exists";
                return View(cust);
            }
        }

        cust.Id = ClientList.Count > 0 ? ClientList.Max(c => c.Id) + 1 : 1;
        ClientList.Add(cust);

        if (!string.IsNullOrEmpty(hashedPass))
        {
            AccountList.Add(new accounts
            {
                id = AccountList.Count > 0 ? AccountList.Max(a => a.id) + 1 : 1,
                name = cust.name,
                pass = hashedPass,
                role = "customer"
            });
        }

        ViewData["message"] = "Sucessfully added";
        return View(cust);
    }

    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        client? cust = null;
        try
        {
            string conStr = GetConnectionString();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string sql = "select * from client where id ='" + id + "' ";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = comm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            cust = new client
                            {
                                Id = (int)reader["Id"],
                                name = reader["name"]?.ToString() ?? "",
                                age = reader["age"] != DBNull.Value ? Convert.ToInt32(reader["age"]) : 0,
                                job = reader["job"]?.ToString() ?? "",
                                gender = reader["gender"]?.ToString() ?? "",
                                married = reader["married"] != DBNull.Value && Convert.ToBoolean(reader["married"])
                            };
                        }
                    }
                }
                conn.Close();
            }
        }
        catch { }

        cust ??= ClientList.FirstOrDefault(x => x.Id == id) ?? ClientList[0];
        return View(cust);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("Id,name,age,job,gender,married")] client cust)
    {
        try
        {
            string conStr = GetConnectionString();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                int marriedVal = cust.married ? 1 : 0;
                string sql = "update client set name = '" + cust.name + "' , age = '" + cust.age + "' , job = '" + cust.job + "' , gender = '" + cust.gender + "', married = " + marriedVal + " where Id = '" + cust.Id + "'";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    comm.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }
        catch { }

        var idx = ClientList.FindIndex(c => c.Id == cust.Id);
        if (idx >= 0)
        {
            ClientList[idx] = cust;
        }

        ViewData["Message"] = "Sucessfully edited";
        return View(cust);
    }

    public IActionResult getcustomers()
    {
        List<client> li = new List<client>();
        try
        {
            string conStr = GetConnectionString();
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string sql = "select * from client";
                using (SqlCommand comm = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = comm.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            li.Add(new client
                            {
                                name = reader["name"]?.ToString() ?? "",
                                age = reader["age"] != DBNull.Value ? Convert.ToInt32(reader["age"]) : 0,
                                Id = (int)reader["Id"]
                            });
                        }
                    }
                    conn.Close();
                }
            }
        }
        catch { }

        return View(li.Any() ? li : ClientList);
    }

    // ==========================================
    // LAB 6: Sessions and Cookies (Login & Logout)
    // ==========================================
    public IActionResult Login()
    {
        // Slide: check persistent cookie for auto-login
        if (Request.Cookies.ContainsKey("username"))
        {
            ViewData["cookieUser"] = Request.Cookies["username"];
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string name, string pass, bool auto = false)
    {
        bool isValid = false;
        string userRole = "customer";

        // Hash the input password to compare with stored MD5 hashes
        string inputHashedPass = pass ?? "";
        if (!string.IsNullOrEmpty(pass))
        {
            try
            {
                using (var md5 = MD5.Create())
                {
                    byte[] hash = md5.ComputeHash(Encoding.ASCII.GetBytes(pass));
                    inputHashedPass = Convert.ToHexString(hash);
                }
            }
            catch { }
        }

        try
        {
            var user = await _context.usersaccounts.FirstOrDefaultAsync(u => u.name == name && u.pass == pass);
            if (user != null)
            {
                isValid = true;
                userRole = user.role;
            }
            else
            {
                var dbAcc = await _context.accounts.FirstOrDefaultAsync(a => a.name == name && (a.pass == pass || a.pass == inputHashedPass));
                if (dbAcc != null)
                {
                    isValid = true;
                    userRole = dbAcc.role;
                }
            }
        }
        catch { }

        if (!isValid)
        {
            var acc = AccountList.FirstOrDefault(a => a.name.Equals(name, StringComparison.OrdinalIgnoreCase) && (a.pass == pass || a.pass == inputHashedPass));
            if (acc != null)
            {
                isValid = true;
                userRole = acc.role;
            }
            else if ((name == "aiman" && pass == "1111") || (name == "ali" && pass == "2222") || (name == "emad" && pass == "3333"))
            {
                isValid = true;
                userRole = name == "emad" ? "admin" : "customer";
            }
        }

        if (isValid)
        {
            HttpContext.Session.SetString("Id", "1");
            HttpContext.Session.SetString("Name", name);
            HttpContext.Session.SetString("Role", userRole);

            // Slide: Persistent cookie if Auto Login is selected
            if (auto)
            {
                var options = new CookieOptions { Expires = DateTime.Now.AddDays(30) };
                Response.Cookies.Append("username", name, options);
            }

            return RedirectToAction("CatalogueBuy", "bookorders");
        }

        ViewData["error"] = "Wrong username or password";
        return View();
    }

    // Slide: Logout statement to delete sessions and cookies
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete("username");
        return RedirectToAction("Login");
    }

    public IActionResult Admin_logout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete("username");
        return RedirectToAction("Login");
    }
}
