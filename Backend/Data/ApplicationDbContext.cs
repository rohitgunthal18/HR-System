using Microsoft.EntityFrameworkCore;
using HRSystemAPI.Models;

namespace HRSystemAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<SalaryRecord> SalaryRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Employee-Department relationship
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Employee-Attendance relationship
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Employee-SalaryRecord relationship
            modelBuilder.Entity<SalaryRecord>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.SalaryRecords)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT", Description = "Information Technology", ManagerName = "John Doe" },
                new Department { Id = 2, Name = "HR", Description = "Human Resources", ManagerName = "Jane Smith" },
                new Department { Id = 3, Name = "Finance", Description = "Finance & Accounting", ManagerName = "Michael Brown" },
                new Department { Id = 4, Name = "Marketing", Description = "Marketing & Sales", ManagerName = "Sarah Johnson" },
                new Department { Id = 5, Name = "Operations", Description = "Operations Management", ManagerName = "David Lee" }
            );

            // Seed admin user (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User 
                { 
                    Id = 1, 
                    Username = "admin", 
                    Email = "admin@hrsystem.com", 
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "Admin",
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}

