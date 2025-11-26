using Group88.Models;
using Group88.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Group88.Controllers;

public class PurchaseController : Controller
{
    private readonly ApplicationDbContext _context;

    public PurchaseController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET
    public IActionResult Index(int id)
    {
        var ticket = _context.Events.Find(id);
        
        if (ticket == null)
        {
            return RedirectToAction("Index", "Events");
        }

        ViewBag.Purchase = new Purchase();
        return View(ticket);
    }

    [HttpPost]
    public IActionResult ConfirmPurchase(Purchase purchase)
    {
        var ticket= _context.Events.Find(purchase.EventId);
        purchase.TotalCost = purchase.Quantity * ticket.Price;
        purchase.PurchaseDate = DateTime.UtcNow;

        ticket.Quantity -= purchase.Quantity;
        
        _context.Purchases.Add(purchase);
        _context.SaveChanges();
        
        return RedirectToAction("Confirmation", new { id = purchase.Id});
    }

    public IActionResult Confirmation(int id)
    {
        var purchase = _context.Purchases
            .Include(p => p.Event)
            .ThenInclude(e => e.Category)
            .FirstOrDefault(p => p.Id == id);

        if (purchase == null)
        {
            return RedirectToAction("Index", "Events");
        }
        
        return View(purchase);
    }
}