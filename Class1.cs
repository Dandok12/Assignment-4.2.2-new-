using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4._2._2__new_
{
    public class Student
    {
        public string StudentId { get; set; }
        public string Name { get; set; } 
        public double GPA { get; set; }

        public override string ToString() => $"{StudentId} - {Name} ({GPA:F2})";
    }
}