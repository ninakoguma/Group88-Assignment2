using Group88.Models;
using Microsoft.EntityFrameworkCore;

namespace Group88.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }
    public DbSet<Event> Events { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Seeding categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Webinar",   Description = "Online sessions and talks." },
            new Category { Id = 2, Name = "Concert",   Description = "Live music and performances." },
            new Category { Id = 3, Name = "Workshop",  Description = "Hands-on learning events." },
            new Category { Id = 4, Name = "Conference",Description = "Multi-speaker/track events." }
        );

        DateTime Utc(int y,int m,int d,int hh,int mm) =>
            DateTime.SpecifyKind(new DateTime(y,m,d,hh,mm,0), DateTimeKind.Utc);

        // Seeding events
        modelBuilder.Entity<Event>().HasData(
            // Webinars (CategoryId = 1)
            new Event { Id = 4, Title = "Intro to UX Webinar", Date = Utc(2025, 10, 18, 18, 30), Price = 0m, Quantity = 200, CategoryId = 1 },
            new Event { Id = 9, Title = "AI for Beginners Webinar", Date = Utc(2025, 11, 15, 19, 00), Price = 10.0m, Quantity = 150, CategoryId = 1 },
            new Event { Id = 10, Title = "Digital Marketing Trends 2025", Date = Utc(2025, 11, 22, 20, 00), Price = 25.0m, Quantity = 120, CategoryId = 1 },
            new Event { Id = 33, Title = "Remote Work Strategies for Canadians", Date = Utc(2025, 11, 05, 19, 00), Price = 0m, Quantity = 0, CategoryId = 1 },
            new Event { Id = 34, Title = "TFSA vs RRSP: Financial Planning", Date = Utc(2025, 11, 28, 18, 30), Price = 15.0m, Quantity = 250, CategoryId = 1 },
            new Event { Id = 35, Title = "Canadian Immigration Updates 2025", Date = Utc(2026, 01, 12, 20, 00), Price = 0m, Quantity = 150, CategoryId = 1 },
            new Event { Id = 36, Title = "First-Time Home Buyer Guide", Date = Utc(2025, 12, 09, 19, 30), Price = 20.0m, Quantity = 0, CategoryId = 1 },
            new Event { Id = 37, Title = "AI Tools for Small Businesses", Date = Utc(2026, 02, 18, 17, 00), Price = 40.0m, Quantity = 200, CategoryId = 1 },
            new Event { Id = 38, Title = "Climate Action: Canada's Roadmap", Date = Utc(2025, 12, 03, 18, 00), Price = 0m, Quantity = 0, CategoryId = 1 },

            // Concerts (CategoryId = 2)
            new Event { Id = 1, Title = "Local Indie Concert", Date = Utc(2025, 11, 05, 01, 00), Price = 25.0m, Quantity = 120, CategoryId = 2 },
            new Event { Id = 2, Title = "Sabrina Carpenter – Short n’ Sweet", Date = Utc(2025, 11, 10, 01, 00), Price = 180.0m, Quantity = 50, CategoryId = 2 },
            new Event { Id = 3, Title = "KATSEYE — First Impact Tour", Date = Utc(2025, 11, 21, 01, 00), Price = 250.0m, Quantity = 100, CategoryId = 2 },
            new Event { Id = 7, Title = "TWICE - This Is For", Date = Utc(2026, 03, 06, 21, 30), Price = 550.0m, Quantity = 80, CategoryId = 2 },
            new Event { Id = 15, Title = "The Weeknd - After Hours Tour", Date = Utc(2026, 08, 15, 20, 00), Price = 199.0m, Quantity = 45, CategoryId = 2 },
            new Event { Id = 16, Title = "Drake - It's All A Blur Tour", Date = Utc(2026, 09, 22, 19, 30), Price = 275.0m, Quantity = 100, CategoryId = 2 },
            new Event { Id = 17, Title = "Shawn Mendes - Wonder World Tour", Date = Utc(2025, 10, 18, 20, 00), Price = 89.0m, Quantity = 45, CategoryId = 2 },
            new Event { Id = 18, Title = "Tyler, The Creator - CALL ME IF YOU GET LOST", Date = Utc(2025, 11, 28, 21, 00), Price = 125.0m, Quantity = 40, CategoryId = 2 },
            new Event { Id = 19, Title = "Arctic Monkeys - The Car Tour", Date = Utc(2026, 03, 15, 19, 00), Price = 110.0m, Quantity = 80, CategoryId = 2 },
            new Event { Id = 20, Title = "SZA - SOS Tour", Date = Utc(2026, 04, 05, 20, 30), Price = 185.0m, Quantity = 25, CategoryId = 2 },

            // Workshops (CategoryId = 3)
            new Event { Id = 5, Title = "Figma Basics Workshop", Date = Utc(2025, 10, 22, 22, 00), Price = 20.0m, Quantity = 30, CategoryId = 3 },
            new Event { Id = 8, Title = "Academy for Lifelong Learning Toronto", Date = Utc(2025, 12, 14, 13, 00), Price = 0m, Quantity = 20, CategoryId = 3 },
            new Event { Id = 13, Title = "Python Crash Course", Date = Utc(2025, 11, 08, 18, 00), Price = 49.99m, Quantity = 0, CategoryId = 3 },
            new Event { Id = 14, Title = "Photography Masterclass", Date = Utc(2025, 11, 25, 17, 30), Price = 89.0m, Quantity = 15, CategoryId = 3 },
            new Event { Id = 21, Title = "TIFF Film Editing Workshop", Date = Utc(2025, 11, 12, 18, 30), Price = 75.0m, Quantity = 0, CategoryId = 3 },
            new Event { Id = 22, Title = "AGO Watercolor Techniques", Date = Utc(2025, 12, 03, 14, 00), Price = 45.0m, Quantity = 10, CategoryId = 3 },
            new Event { Id = 23, Title = "ROM Archaeology Dig Simulation", Date = Utc(2026, 01, 20, 10, 00), Price = 65.0m, Quantity = 25, CategoryId = 3 },
            new Event { Id = 24, Title = "Coding for Kids @ Toronto Library", Date = Utc(2025, 11, 25, 16, 00), Price = 0m, Quantity = 10, CategoryId = 3 },
            new Event { Id = 25, Title = "CN Tower Photography Masterclass", Date = Utc(2026, 02, 14, 17, 00), Price = 120.0m, Quantity = 0, CategoryId = 3 },
            new Event { Id = 26, Title = "Kensington Market Food Tour Workshop", Date = Utc(2025, 12, 10, 11, 00), Price = 85.0m, Quantity = 18, CategoryId = 3 },

            // Conferences (CategoryId = 4)
            new Event { Id = 6, Title = "Tech Conf: Frontend 2025", Date = Utc(2025, 12, 02, 14, 00), Price = 199.0m, Quantity = 400, CategoryId = 4 },
            new Event { Id = 31, Title = "Toronto Real Estate Forum", Date = Utc(2026, 01, 15, 8, 00), Price = 450.0m, Quantity = 75, CategoryId = 4 },
            new Event { Id = 32, Title = "Digital Finance Summit Toronto", Date = Utc(2025, 11, 30, 9, 30), Price = 325.0m, Quantity = 120, CategoryId = 4 },
            new Event { Id = 39, Title = "Toronto Health Innovation Summit", Date = Utc(2026, 03, 22, 8, 30), Price = 375.0m, Quantity = 0, CategoryId = 4 },
            new Event { Id = 40, Title = "Canadian Startup & VC Conference", Date = Utc(2025, 10, 30, 9, 00), Price = 275.0m, Quantity = 80, CategoryId = 4 }

            
        );

    }

}
