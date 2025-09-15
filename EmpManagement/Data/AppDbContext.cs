using EmpManagement.Data;
using EmpManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpManagement.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
