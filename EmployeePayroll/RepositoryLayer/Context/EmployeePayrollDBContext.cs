using CommonLayer.Model;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Context
{
    public class EmployeePayrollDBContext : DbContext
    {
        public EmployeePayrollDBContext(DbContextOptions<EmployeePayrollDBContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
