using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.Persistence;

public sealed class StudentRegistrationDbContext : DbContext
{
    public StudentRegistrationDbContext(DbContextOptions<StudentRegistrationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.Id);
            entity.Property(student => student.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(student => student.LastName).HasMaxLength(100).IsRequired();
            entity.Property(student => student.Email).HasMaxLength(256).IsRequired();
        });
    }
}
