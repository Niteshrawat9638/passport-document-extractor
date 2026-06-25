using Microsoft.EntityFrameworkCore;
using PassportDocumentExtractor.Models;

namespace PassportDocumentExtractor.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PassportMaster> PassportMasters { get; set; }
        public DbSet<PassengerDocument> PassengerDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<PassengerDocument>()
                .HasOne(pd => pd.PassportMaster)
                .WithMany(pm => pm.PassengerDocuments)
                .HasForeignKey(pd => pd.PassportMasterId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
