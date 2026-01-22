using Microsoft.EntityFrameworkCore;

namespace SIXTEEN_CLOTHING.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }
        public DbSet<SIXTEEN_CLOTHING.Models.LatestProducts> Products { get; set; }
    }
}
