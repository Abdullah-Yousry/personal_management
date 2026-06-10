using Microsoft.EntityFrameworkCore;

namespace PersonalManegement.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }
       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure Category
            modelBuilder.Entity<Category>(category =>
            {
                category.HasKey(c => c.CategoryId);
                category.Property(c => c.Name).HasMaxLength(100);
                // Category has one user & user has many categories
                category.HasOne(c => c.User)
                .WithMany(u => u.Categories)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            });


            // Configure Session
            modelBuilder.Entity<Session>(session =>
            {
                session.HasKey(t => t.SessionId);
                session.Property(t => t.Description).HasMaxLength(300);
                // Session has one Category & Category has many Sessions
                session.HasOne(s=>s.Category)
                .WithMany(c=>c.Sessions)
                .HasForeignKey(s=>s.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
            });
            // Configuer User
            modelBuilder.Entity<User>(user =>
            {
                user.HasKey(u => u.UserId);
                user.Property(u => u.Name).IsRequired().HasMaxLength(50);
                user.Property(u => u.PasswordHash).IsRequired().HasMaxLength(100);
                user.Property(u => u.Email).IsRequired().HasMaxLength(100);
                // User have many Sessions
                user.HasMany(u => u.Sessions)
                    .WithOne(s => s.User)
                    .HasForeignKey(s=> s.UserId)
                    .OnDelete(DeleteBehavior.Restrict); // Restrict cause when you delete goes like this (user <-- category <-- session)
            });
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}