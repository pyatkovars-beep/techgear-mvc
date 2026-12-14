using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Ghjtrn_yf_dnjhybr.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Мыши" },
                new Category { Id = 2, Name = "Клавиатуры" },
                new Category { Id = 3, Name = "Мониторы" },
                new Category { Id = 4, Name = "Гарнитуры" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Logitech G304 Wireless", Brand = "Logitech", Price = 3490, Stock = 15, CategoryId = 1 },
                new Product { Id = 2, Name = "Keychron K2 Pro", Brand = "Keychron", Price = 8990, Stock = 8, CategoryId = 2 },
                new Product { Id = 3, Name = "AOC 24G2SP 165Hz", Brand = "AOC", Price = 14990, Stock = 5, CategoryId = 3 }
            );
        }
    }
}