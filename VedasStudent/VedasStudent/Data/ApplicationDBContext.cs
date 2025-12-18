using Microsoft.EntityFrameworkCore;
using VedasStudent.Models;

namespace VedasStudent.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { }
        //public DbSet<Student> student { get; set; }
        public DbSet<Student> Student { get; set; }
    }
}
