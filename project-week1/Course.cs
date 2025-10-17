using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_week1
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Instructor { get; set; }
        public int Instructor_id { get; set; }

        public ICollection<CourseStudent> courseStudents { get; set; }
        public ICollection<Session> sessions { get; set; }
    }
}
