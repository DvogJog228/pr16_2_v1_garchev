using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr16_2_v1_grachev
{
    class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Group { get; set; }
        public double AverageScore { get; set; }

        public override string ToString()
        {
            return $"{LastName} {FirstName} ({Group})";
        }
    }
}
