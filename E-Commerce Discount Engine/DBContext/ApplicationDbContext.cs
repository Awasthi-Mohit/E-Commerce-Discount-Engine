using E_Commerce_Discount_Engine.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Discount_Engine.DBContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cratitems> Cratitems { get; set; }
    }
}
