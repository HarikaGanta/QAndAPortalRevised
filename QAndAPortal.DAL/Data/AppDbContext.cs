using Microsoft.EntityFrameworkCore;
using QAndAPortal.DAL.Entities.User;

namespace QAndAPortal.DAL;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> User { get; set; }
    public DbSet<Question> Question { get; set; }
    public DbSet<Answer> Answers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(u => u.Question)
            .WithOne(q => q.User)
            .HasForeignKey(q => q.UserId);

        modelBuilder.Entity<Question>()
            .HasMany(q => q.Answer)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.QuestionId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Answer)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        modelBuilder.Entity<User>()
            .Property(u => u.Privilege)
            .HasConversion<string>();

        modelBuilder.Entity<User>()
            .Property(u => u.AdminStatus)
            .HasConversion<string>();

    }


}