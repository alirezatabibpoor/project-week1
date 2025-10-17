using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_week1
{
    public class AppDbContext:DbContext
    {
        public DbSet<Student>Students { get; set; }
        public DbSet<Instructor> instructors { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Session> sessions {  get; set; }

        public DbSet<CourseStudent> courseStudents { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CourseStudent>().HasKey(cs => new { cs.courseid, cs.studentid });

            modelBuilder.Entity<CourseStudent>().HasOptional(cs => cs.Course).WithMany(c => c.courseStudents).HasForeignKey(cs => cs.courseid);


        }
    }
}
