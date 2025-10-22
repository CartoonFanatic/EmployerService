using EmployerService.models;
using Microsoft.EntityFrameworkCore;

namespace EmployerService.Data
{ 
    public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
    {
    }

    public DbSet<Employee>? Employees { get; set; }
    }
}
