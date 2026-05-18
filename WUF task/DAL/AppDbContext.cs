using Microsoft.EntityFrameworkCore;
using WUF_task.Models;

namespace WUF_task.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<Members> Member { get; set; }
        public DbSet<Position> Positions { get; set; }
    }
    
}
