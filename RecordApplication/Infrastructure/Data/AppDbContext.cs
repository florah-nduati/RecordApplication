using Microsoft.EntityFrameworkCore;
using RecordApplication.Entities;


namespace RecordApplication.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Record> Records { get; set; }
    }
}
