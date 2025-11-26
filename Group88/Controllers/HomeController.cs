using Group88.Data;
using Group88.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Group88.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var events = await _context.Events
            .Include(e => e.Category)
            .Where(e => e.Date >= now)
            .OrderBy(e => e.Date)
            .Take(3)
            .ToListAsync();

        return View(events);
    }
}