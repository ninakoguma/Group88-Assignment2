using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Group88.Models;

public class Event
{
    public int Id { get; set; }
    
    [MaxLength(150)]
    public string Title { get; set; } = "";
    
    public DateTime Date { get; set; }
    
    [Precision(10, 2)]
    public decimal Price { get; set; }
    
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; } 
    
    // FK to Category
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    
}