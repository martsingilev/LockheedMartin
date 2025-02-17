using LockheedMartin.Models;
using Microsoft.EntityFrameworkCore;

namespace LockheedMartin.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<Plane> Planes { get; set; }
        public DbSet<PlaneType> PlaneTypes { get; set; }
        public DbSet<Inquiry> Inquiries { get; set; }
    }
}
