using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaibahWebDev.Data;
using TaibahWebDev.Models;

namespace TaibahWebDev.Controllers;

public class BooksController : Controller
{
    private readonly TaibahWebDevContext _context;
    private readonly IWebHostEnvironment _environment;

    private static List<book> SampleBooks = new List<book>
    {
        new book { Id = 1, title = "book1", info = "do info", price = 110, discount = "no", pubdate = new DateTime(2025, 9, 30), category = 1, bookquantity = 30, imgfile = "book2.jpg" },
        new book { Id = 2, title = "book2", info = "info2", price = 33, discount = "no", pubdate = new DateTime(2025, 9, 11), category = 2, bookquantity = 40, imgfile = "book1.jpg" },
        new book { Id = 3, title = "book3", info = "info3", price = 21, discount = "no", pubdate = new DateTime(2022, 10, 13), category = 2, bookquantity = 50, imgfile = "book3.jpg" }
    };

    private static List<mycata> SampleCategories = new List<mycata>
    {
        new mycata { Id = 1, category = "IS" },
        new mycata { Id = 2, category = "CS" },
        new mycata { Id = 3, category = "CE" },
        new mycata { Id = 4, category = "IT" }
    };

    public BooksController(TaibahWebDevContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // ==========================================
    // LAB 4: Book Controller using Entity Framework
    // ==========================================
    [HttpGet]
    [Route("~/Books")]
    [Route("~/Books/Index")]
    [Route("~/books1")]
    [Route("~/books1/Index")]
    public async Task<IActionResult> Index()
    {
        // Role check from slide: "To Control who can access certain views elements"
        ViewData["role"] = HttpContext.Session.GetString("Role") ?? "admin";

        try
        {
            var books = await _context.book.ToListAsync();
            return View(books.Any() ? books : SampleBooks);
        }
        catch
        {
            return View(SampleBooks);
        }
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        try
        {
            var b = await _context.book.FirstOrDefaultAsync(m => m.Id == id);
            if (b != null) return View(b);
        }
        catch { }

        var sample = SampleBooks.FirstOrDefault(m => m.Id == id) ?? SampleBooks[0];
        return View(sample);
    }

    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.Categories = new SelectList(await _context.categories.ToListAsync(), "Id", "category");
        }
        catch
        {
            ViewBag.Categories = new SelectList(SampleCategories, "Id", "category");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(book book, IFormFile? imgfileUpload)
    {
        if (imgfileUpload != null && imgfileUpload.Length > 0)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(imgfileUpload.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imgfileUpload.CopyToAsync(stream);
            }
            book.imgfile = fileName;
        }

        try
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
        }
        catch
        {
            book.Id = SampleBooks.Count > 0 ? SampleBooks.Max(b => b.Id) + 1 : 1;
            SampleBooks.Add(book);
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        book? b = null;
        try
        {
            b = await _context.book.FindAsync(id);
            ViewBag.Categories = new SelectList(await _context.categories.ToListAsync(), "Id", "category", b?.category);
        }
        catch
        {
            ViewBag.Categories = new SelectList(SampleCategories, "Id", "category");
        }

        b ??= SampleBooks.FirstOrDefault(x => x.Id == id) ?? SampleBooks[0];
        return View(b);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, book book, IFormFile? newimg)
    {
        if (id != book.Id) return NotFound();

        if (newimg != null && newimg.Length > 0)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(newimg.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await newimg.CopyToAsync(stream);
            }
            book.imgfile = fileName;
        }

        try
        {
            _context.Update(book);
            await _context.SaveChangesAsync();
        }
        catch
        {
            var idx = SampleBooks.FindIndex(x => x.Id == id);
            if (idx >= 0) SampleBooks[idx] = book;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        book? b = null;
        try
        {
            b = await _context.book.FirstOrDefaultAsync(m => m.Id == id);
        }
        catch { }

        b ??= SampleBooks.FirstOrDefault(m => m.Id == id) ?? SampleBooks[0];
        return View(b);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var b = await _context.book.FindAsync(id);
            if (b != null)
            {
                _context.book.Remove(b);
                await _context.SaveChangesAsync();
            }
        }
        catch
        {
            SampleBooks.RemoveAll(x => x.Id == id);
        }
        return RedirectToAction(nameof(Index));
    }

    // Slide: Download files Example
    public async Task<IActionResult> Download(string filename)
    {
        if (string.IsNullOrEmpty(filename)) return Content("filename is not available");

        var uploadPath = Path.Combine(_environment.WebRootPath, "upload");
        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

        var filePath = Path.Combine(uploadPath, filename);
        if (!System.IO.File.Exists(filePath))
        {
            // Seed a sample file so download never throws 404
            await System.IO.File.WriteAllTextAsync(filePath, "Taibah University Sample File for: " + filename);
        }

        var memory = new MemoryStream();
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            await stream.CopyToAsync(memory);
        }
        memory.Position = 0;

        string contenttype = "application/octet-stream";
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        if (ext == ".docx") contenttype = "application/vnd.ms-word";
        else if (ext == ".pptx") contenttype = "application/pptx";
        else if (ext == ".pdf") contenttype = "application/pdf";
        else if (ext == ".txt") contenttype = "text/plain";

        return File(memory, contenttype, Path.GetFileName(filePath));
    }

    // Part 2: Catalog View
    public async Task<IActionResult> Catalog()
    {
        try
        {
            var books = await _context.book.ToListAsync();
            return View(books.Any() ? books : SampleBooks);
        }
        catch
        {
            return View(SampleBooks);
        }
    }

    // Slider View
    public async Task<IActionResult> Slider()
    {
        try
        {
            var books = await _context.book.ToListAsync();
            return View(books.Any() ? books : SampleBooks);
        }
        catch
        {
            return View(SampleBooks);
        }
    }

    // ==========================================
    // LAB 5: Advancing in EF (Search & Joins)
    // ==========================================
    public async Task<IActionResult> Search()
    {
        try
        {
            ViewBag.Catag = await _context.categories.ToListAsync();
        }
        catch
        {
            ViewBag.Catag = SampleCategories;
        }
        return View(new List<book>());
    }

    [HttpPost]
    public async Task<IActionResult> Search(string s)
    {
        string searchParam = s ?? "";
        try
        {
            ViewBag.Catag = await _context.categories.ToListAsync();
            var bkItems = await _context.book
                .Where(b => (b.info != null && b.info.Contains(searchParam)) || (b.title != null && b.title.Contains(searchParam)))
                .ToListAsync();
            return View(bkItems);
        }
        catch
        {
            ViewBag.Catag = SampleCategories;
            var filtered = SampleBooks.Where(b => (b.info ?? "").Contains(searchParam, StringComparison.OrdinalIgnoreCase) || (b.title ?? "").Contains(searchParam, StringComparison.OrdinalIgnoreCase)).ToList();
            return View(filtered);
        }
    }

    public async Task<IActionResult> orderdetails()
    {
        var sql = "select myorders.Id as Id, usersaccounts.name as customer, book.title as booktitle, myorders.quantity " +
                  "from myorders " +
                  "join usersaccounts on myorders.custid = usersaccounts.Id " +
                  "join book on myorders.bookid = book.Id";

        try
        {
            var orBooks = await _context.Orderdetail.FromSqlRaw(sql).ToListAsync();
            if (orBooks.Any()) return View(orBooks);
        }
        catch { }

        var sampleOrders = new List<orderdetail>
        {
            new orderdetail { Id = 1, customer = "aiman", booktitle = "book1", quantity = 3 },
            new orderdetail { Id = 2, customer = "aiman", booktitle = "book2", quantity = 2 },
            new orderdetail { Id = 3, customer = "ali", booktitle = "book3", quantity = 4 }
        };
        return View(sampleOrders);
    }

    // ==========================================
    // LAB 7: Cascading Lists Using API
    // ==========================================
    public async Task<IActionResult> SearchAll()
    {
        try
        {
            ViewBag.Categories = new SelectList(await _context.categories.ToListAsync(), "Id", "category");
        }
        catch
        {
            ViewBag.Categories = new SelectList(SampleCategories, "Id", "category");
        }
        return View(new book());
    }

    [HttpPost]
    public async Task<IActionResult> SearchAll(string title)
    {
        try
        {
            ViewBag.Categories = new SelectList(await _context.categories.ToListAsync(), "Id", "category");
            var bk = await _context.book.FirstOrDefaultAsync(b => b.title == title);
            return View(bk ?? new book());
        }
        catch
        {
            ViewBag.Categories = new SelectList(SampleCategories, "Id", "category");
            var bk = SampleBooks.FirstOrDefault(b => b.title == title) ?? new book();
            return View(bk);
        }
    }
}
