using Microsoft.EntityFrameworkCore;
using WebAPI_Core.Model;

namespace WebAPI_Core.Data
{
    public class AppDbContext : DbContext
    {
        
         public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
