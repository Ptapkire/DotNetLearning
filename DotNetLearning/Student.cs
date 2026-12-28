using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
    public class Student
    {
        public int rollNo = 12;

        public string studentName;

        public string productName { get; set; } = string.Empty;

        public string productCategory { get; set; } = "Electronics";

        public int studentAge { get; set; } = 22;

        public Student()
        {
            studentName = "Ram";
        }
    }
}
