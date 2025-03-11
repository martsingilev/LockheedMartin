using LockheedMartin.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LockheedMartin.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure the one-to-many relationship between Plane and PlaneImage
            builder.Entity<PlaneImage>()
                .HasOne(pi => pi.Plane)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.PlaneId)
                .OnDelete(DeleteBehavior.Cascade); // Automatically delete images when the plane is deleted
        }

        public DbSet<Plane> Planes { get; set; }
        public DbSet<PlaneType> PlaneTypes { get; set; }
        public DbSet<Inquiry> Inquiries { get; set; }
        public DbSet<InquiryStatusHistory> StatusHistories { get; set; }
    }
}
