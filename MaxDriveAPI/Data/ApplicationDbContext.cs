using MaxDriveAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MaxDriveAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Accessory> Accessories => Set<Accessory>();
    }
}
