using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MVC_CRUD_Core.Models;

namespace MVC_CRUD_Core.DBContext
{
    public class AppDBContext : DbContext
    {
        private readonly DbContext _context;
        private readonly Employee _employee;
        private readonly Department _department;
        public AppDBContext(DbContextOptions<AppDBContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Department>().HasData(
               new Department { DepartmentID = 1, Name = "HR" },
               new Department { DepartmentID = 2, Name = "IT" },
               new Department { DepartmentID = 3, Name = "Finance" }
           );            
            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeID = 1, Name = "Alice", Email = "alice@company.com", Position = "HR Manager", DepartmentID = 1 },
                new Employee { EmployeeID = 2, Name = "Bob", Email = "bob@company.com", Position = "Software Engineer", DepartmentID = 2 },
                new Employee { EmployeeID = 3, Name = "Charlie", Email = "charlie@company.com", Position = "Accountant", DepartmentID = 3 }
            );
        }
        public DbSet<Employee> Employees { get;set; }
        public DbSet<Department> Department { get; set; }
    }
}
