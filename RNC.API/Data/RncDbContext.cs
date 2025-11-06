using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RNC.API.Models;

namespace RNC.API.Data
{
    public class RncDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public RncDbContext(DbContextOptions<RncDbContext> options) : base(options)
        {
        }

        public DbSet<Rnc> Rncs { get; set; } = null!;
        public DbSet<RncComment> RncComments { get; set; } = null!;
        public DbSet<RncAttachment> RncAttachments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ApplicationUser configuration
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.FullName).HasMaxLength(255);
                entity.Property(e => e.Department).HasMaxLength(100);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Rnc configuration
            modelBuilder.Entity<Rnc>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Number).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.Priority).IsRequired();
                
                entity.HasIndex(e => e.Number).IsUnique();
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.CreatedByUserId);

                // Relationships
                entity.HasOne(e => e.CreatedByUser)
                    .WithMany(u => u.RncsCreated)
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AssignedToUser)
                    .WithMany(u => u.RncsAssigned)
                    .HasForeignKey(e => e.AssignedToUserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(e => e.Comments)
                    .WithOne(c => c.Rnc)
                    .HasForeignKey(c => c.RncId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Attachments)
                    .WithOne(a => a.Rnc)
                    .HasForeignKey(a => a.RncId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // RncComment configuration
            modelBuilder.Entity<RncComment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Content).IsRequired();
                entity.HasIndex(e => e.RncId);
                entity.HasIndex(e => e.CreatedAt);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // RncAttachment configuration
            modelBuilder.Entity<RncAttachment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.FileType).HasMaxLength(100);
                entity.Property(e => e.FilePath).IsRequired();
                entity.HasIndex(e => e.RncId);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
