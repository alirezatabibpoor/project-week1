using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_week1
{
    public class Session
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public float duration { get; set; }

        public int courseid { get; set; }
        public Course course { get; set; }
    }
}
