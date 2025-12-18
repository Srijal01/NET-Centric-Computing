using Microsoft.EntityFrameworkCore;
using MyProject_Code_First_Approach.Models;

namespace MyProject_Code_First_Approach.Service
{
    public class CollegeAppDbContext:DbContext
    {
        public CollegeAppDbContext(DbContextOptions<CollegeAppDbContext> options) : base(options) { }
        public DbSet<College>College { get; set; }
    }
}
