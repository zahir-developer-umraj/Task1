using Microsoft.EntityFrameworkCore;
using Task1.Model;

namespace Task1.DBContextClass
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) 
        {
            
        }

        public DbSet<Student> tbl_student { get; set; }

        public DbSet<Instructor> tbl_instructor { get; set; }

        public DbSet<Course> tbl_course { get; set; }

        public DbSet<Enrollment> tbl_enrollment { get; set; }
    }
}
