using Api_Relations_Mapper_Task.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Relations_Mapper_Task.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
