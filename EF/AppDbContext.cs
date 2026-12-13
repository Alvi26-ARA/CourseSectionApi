using Course.Model;
using CourseSectionApi.Model;
using Microsoft.EntityFrameworkCore;

namespace Course.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}
        public DbSet<User> Users { get; set; }
        public DbSet<Course.Model.Course> Courses { get; set; }
        public DbSet<Section> Sections { get; set; }
    }
}
