using Microsoft.EntityFrameworkCore;
namespace DemoEntiy.DBContextData
{
    public class SchoolDBContext : DbContext
    {
        public SchoolDBContext(DbContextOptions<SchoolDBContext> options) :base(options)
        { 
        
        }

        public DbSet<Entity.student> students { get; set; }

    }
}
