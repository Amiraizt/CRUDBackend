using DatabandTask.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatabandTask.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<DailyTask> Tasks { get; set; }
    }
}
