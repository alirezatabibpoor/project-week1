using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_week1
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string email { get; set; }
        public ICollection<Course> courses { get; set; }
    }
}
