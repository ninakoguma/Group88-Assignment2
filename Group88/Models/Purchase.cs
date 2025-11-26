using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Group88.Models;

public class Purchase
{
    public int Id { get; set; }
    
    public DateTime PurchaseDate { get; set; }
    
    public string GuestName { get; set; } = "";
    
    [EmailAddress]
    public string GuestEmail { get; set; } = "";
    
    [Precision(12,2)]
    public decimal TotalCost { get; set; }
    
    // Event relationships
    public int EventId { get; set; }
    public Event? Event { get; set; }
    
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
    
    [Precision(10,2)]

    public decimal UnitPrice { get; set; }
    // Total cost calc will be purchase.TotalCost = purchase.Items.Sum(i => i.Quantity * i.UnitPrice);
    // Users are limited 
}