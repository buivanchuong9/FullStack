using BE.Models;
using Microsoft.EntityFrameworkCore;

namespace BE.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<InterventionProgram> Programs => Set<InterventionProgram>();
    public DbSet<Child> Children => Set<Child>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<LessonSession> Sessions => Set<LessonSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // Giờ hẹn lưu theo giờ địa phương (không đổi múi giờ)
        modelBuilder.Entity<Appointment>()
            .Property(a => a.Time)
            .HasColumnType("timestamp without time zone");
    }
}
