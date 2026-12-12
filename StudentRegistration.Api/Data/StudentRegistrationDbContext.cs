using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.Data;

public partial class StudentRegistrationDbContext : DbContext
{
    public StudentRegistrationDbContext(DbContextOptions<StudentRegistrationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseOffering> CourseOfferings { get; set; }

    public virtual DbSet<RegistrationStatus> RegistrationStatuses { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC0765B78AD1");

            entity.HasIndex(e => e.CourseNumber, "UQ__Courses__A98290ED824109FE").IsUnique();

            entity.Property(e => e.CourseNumber).HasMaxLength(20);
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(150);

            entity.HasMany(d => d.Courses).WithMany(p => p.PrerequisiteCourses)
                .UsingEntity<Dictionary<string, object>>(
                    "CoursePrerequisite",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CoursePrerequisites_Course"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("PrerequisiteCourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CoursePrerequisites_Prerequisite"),
                    j =>
                    {
                        j.HasKey("CourseId", "PrerequisiteCourseId");
                        j.ToTable("CoursePrerequisites");
                    });

            entity.HasMany(d => d.PrerequisiteCourses).WithMany(p => p.Courses)
                .UsingEntity<Dictionary<string, object>>(
                    "CoursePrerequisite",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("PrerequisiteCourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CoursePrerequisites_Prerequisite"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CoursePrerequisites_Course"),
                    j =>
                    {
                        j.HasKey("CourseId", "PrerequisiteCourseId");
                        j.ToTable("CoursePrerequisites");
                    });
        });

        modelBuilder.Entity<CourseOffering>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC072C78183B");

            entity.HasIndex(e => new { e.Year, e.Semester }, "IX_Courses_SemesterYear");
            entity.HasIndex(e => e.StartDate, "IX_CourseOfferings_StartDate");

            entity.Property(e => e.Semester).HasMaxLength(20);
            entity.Property(e => e.StartDate).HasColumnType("date").IsRequired();

            entity.HasOne(d => d.Course).WithMany(p => p.CourseOfferings)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseOfferings_Courses");
        });

        modelBuilder.Entity<RegistrationStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Registra__3214EC07D4B5024F");

            entity.HasIndex(e => e.Name, "UQ__Registra__737584F6F8EC67B1").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(20);
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentC__3214EC0736963608");

            entity.HasIndex(e => new { e.StatusId, e.CreatedAt }, "IX_StudentCourses_Status");

            entity.HasIndex(e => new { e.UserId, e.CourseOfferingId, e.Id }, "IX_StudentCourses_UserCourse").IsDescending(false, false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.CourseOffering).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.CourseOfferingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourses_Courses");

            entity.HasOne(d => d.Status).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourses_Statuses");

            entity.HasOne(d => d.SubmittedByUser).WithMany(p => p.StudentCourseSubmittedByUsers)
                .HasForeignKey(d => d.SubmittedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourses_SubmittedBy");

            entity.HasOne(d => d.User).WithMany(p => p.StudentCourseUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourses_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07292F87A0");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534E4A413D7").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
