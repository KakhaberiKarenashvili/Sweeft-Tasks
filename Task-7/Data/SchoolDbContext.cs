using Microsoft.EntityFrameworkCore;

namespace Task_7.Entity;

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options) { }

    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Pupil> Pupils { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Teacher>()
            .HasMany(t => t.Pupils)
            .WithMany(p => p.Teachers)
            .UsingEntity(j => j.ToTable("TeacherPupil"));
    }
}