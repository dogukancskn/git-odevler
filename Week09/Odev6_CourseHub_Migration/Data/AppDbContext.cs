using System;
using Microsoft.EntityFrameworkCore;
using Odev5_CourseHub_Ef.Models;

namespace Odev5_CourseHub_Ef.Data;

public class AppDbContext : DbContext
{
    public DbSet<Instructor> Instructor { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1400;Database=CourseHubMigDb;User Id=sa;Password=Doki1978;TrustServerCertificate=True");
        }
    }
}
