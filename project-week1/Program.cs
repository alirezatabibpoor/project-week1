using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_week1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var student = new Student() { Name = "ali", email = "jbj" };
            var instructor = new Instructor() { Name = "hasan", Description = "doctor" };
            var course = new Course() { Title = "math", Description = "algorithmis", Instructor = instructor.ToString() };
            var session = new Session() { Date= DateTime.Now ,duration=2.5f ,course=course};

            course.courseStudents = new List<CourseStudent>
            { new CourseStudent {student= student} };
        }
    }
}
