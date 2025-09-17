using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Databases
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

       
    }
}
