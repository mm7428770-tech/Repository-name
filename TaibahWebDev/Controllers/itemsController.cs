using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaibahWebDev.Data;
using TaibahWebDev.Models;

namespace TaibahWebDev.Controllers;

public class itemsController : Controller
{
    private readonly TaibahWebDevContext _context;

    private static List<items> DefaultItems = new List<items>
    {
        new items { Id = 1, description = "pepsi", price = 2, quantity = 1000 },
        new items { Id = 2, description = "rice", price = 35, quantity = 150 },
        new items { Id = 3, description = "tea", price = 10, quantity = 500 }
    };

    public itemsController(TaibahWebDevContext context)
    {
        _context = context;
    }

    // GET: items
    public async Task<IActionResult> Index()
    {
        try
        {
            var list = await _context.items.ToListAsync();
            return View(list.Any() ? list : DefaultItems);
        }
        catch
        {
            return View(DefaultItems);
        }
    }

    // GET: items/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        try
        {
            var item = await _context.items.FirstOrDefaultAsync(m => m.Id == id);
            if (item != null) return View(item);
        }
        catch { }

        var fallback = DefaultItems.FirstOrDefault(m => m.Id == id) ?? DefaultItems[0];
        return View(fallback);
    }

    // GET: items/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: items/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,description,price,quantity")] items items)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(items);
                await _context.SaveChangesAsync();
            }
            catch
            {
                items.Id = DefaultItems.Count > 0 ? DefaultItems.Max(i => i.Id) + 1 : 1;
                DefaultItems.Add(items);
            }
            return RedirectToAction(nameof(Index));
        }
        return View(items);
    }

    // GET: items/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        items? item = null;
        try
        {
            item = await _context.items.FindAsync(id);
        }
        catch { }

        item ??= DefaultItems.FirstOrDefault(m => m.Id == id) ?? DefaultItems[0];
        return View(item);
    }

    // POST: items/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,description,price,quantity")] items items)
    {
        if (id != items.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(items);
                await _context.SaveChangesAsync();
            }
            catch
            {
                var idx = DefaultItems.FindIndex(i => i.Id == id);
                if (idx >= 0) DefaultItems[idx] = items;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(items);
    }

    // GET: items/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        items? item = null;
        try
        {
            item = await _context.items.FirstOrDefaultAsync(m => m.Id == id);
        }
        catch { }

        item ??= DefaultItems.FirstOrDefault(m => m.Id == id) ?? DefaultItems[0];
        return View(item);
    }

    // POST: items/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var item = await _context.items.FindAsync(id);
            if (item != null)
            {
                _context.items.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
        catch
        {
            DefaultItems.RemoveAll(i => i.Id == id);
        }
        return RedirectToAction(nameof(Index));
    }
}
