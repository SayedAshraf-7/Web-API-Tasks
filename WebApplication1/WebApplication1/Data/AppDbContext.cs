using Microsoft.EntityFrameworkCore;
using WebApplication1.Data.Models;

namespace WebApplication1.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Name = "HTML",
                    Description = "HTML Fundamentals",
                    Duration = 30
                },
                new Course
                {
                    Id = 2,
                    Name = "CSS",
                    Description = "CSS Fundamentals",
                    Duration = 25
                },
                new Course
                {
                    Id = 3,
                    Name = "JavaScript",
                    Description = "JavaScript Basics",
                    Duration = 45
                },
                new Course
                {
                    Id = 4,
                    Name = "C#",
                    Description = "C# Programming",
                    Duration = 60
                },
                new Course
                {
                    Id = 5,
                    Name = "ASP.NET Core",
                    Description = "Building Web APIs",
                    Duration = 50
                }
            );
        }
    }
}