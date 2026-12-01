using Microsoft.EntityFrameworkCore;
using CodeFirstDemo.Models;

namespace CodeFirstDemo.Data
{
    public class ApplicationDbContext:DbContext
    {
public ApplicationDbContext(DbContextOptions options) : base(options)
        { }
         public DbSet<Student> Student { get; set; }
         public DbSet<Course> Course { get; set; }
    }
}
