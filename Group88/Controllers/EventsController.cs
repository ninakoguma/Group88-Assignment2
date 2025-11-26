using System;
using System.Linq;
using System.Threading.Tasks;
using Group88.Data;
using Group88.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Group88.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search = null, int?
            categoryId = null, string? sort = null, string? status = null)
        {
            var now = DateTime.UtcNow;

            var query = _context.Events
                .Include(e => e.Category)
                .Where(e => e.Date >= now)
                .OrderBy(e => e.Date)
                .AsNoTracking()
                .AsQueryable();

            
            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(e => e.Title.ToLower().Contains(term));
            }
            
            // Category sort
            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }
            
            // Date / Price sort
            switch (sort)
            {
                case "date_desc":
                    query = query.OrderByDescending(e => e.Date).ThenBy(e => e.Id);
                    break;
                case "price_asc":
                    query = query.OrderBy(e => e.Price).ThenBy(e => e.Date);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(e => e.Price).ThenBy(e => e.Date);
                    break;
                default:
                    query = query.OrderBy(e => e.Date).ThenBy(e => e.Id);
                    break;
            }
            
            // Ticket availability
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("available", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(e => e.Quantity > 0);
                }
                else if (status.Equals("soldout", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(e => e.Quantity <= 0);
                }
            }

            
            // For passing data to view
            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.Sort = sort;
            ViewBag.Status = status;
            

            var items = await query.ToListAsync();
            return View(items);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Date,Price,Quantity,CategoryId")] Event _event)
        {
            _event.Date = ToUtc(_event.Date);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(_event.CategoryId);
                return View(_event);
            }

            _context.Events.Add(_event);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var _event = await _context.Events.FindAsync(id);
            if (_event == null) { return RedirectToAction(nameof(Index)); }

            await LoadCategoriesAsync(_event.CategoryId);
            return View(_event);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Date,Price,Quantity,CategoryId")] Event _event)
        {
            if (id != _event.Id) { return RedirectToAction(nameof(Index)); }

            _event.Date = ToUtc(_event.Date);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(_event.CategoryId);
                return View(_event);
            }

            _context.Update(_event);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var _event = await _context.Events
                .Include(e => e.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (_event == null) { return RedirectToAction(nameof(Index)); }
            return View(_event);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var _event = await _context.Events.FindAsync(id);
            if (_event != null)
            {
                _context.Events.Remove(_event);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var _event = await _context.Events
                .Include(e => e.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (_event == null) return NotFound();
            return View(_event);
        }

        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Unspecified)
                return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            return dt.ToUniversalTime();
        }

        private async Task LoadCategoriesAsync(int? selectedId = null)
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }
    }
}