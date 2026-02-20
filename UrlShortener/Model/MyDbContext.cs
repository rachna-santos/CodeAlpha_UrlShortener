using Microsoft.EntityFrameworkCore;

namespace UrlShortener.Model
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) 
        {
                
        }
        public DbSet<UrlMapping> urlMappings { get; set; }
    }
}
