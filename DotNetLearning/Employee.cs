using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
    public class Employee
    {
        public int EmpId { get; set; }

        public string EmpFirstName { get; set; } = string.Empty;

        public string EmpLastName { get; set; } = string.Empty;

        public bool IsActive {  get; set; }

        public void printFullName()
        {
            var fullName = EmpFirstName + " " + EmpLastName;
            Console.WriteLine("Full Name : " + fullName);
        }

        public int addTwoNum(int num1, int num2)
        {
            var result = num1 + num2;
            return result;
        }

        public int empId()
        {
            return EmpId;
        }


    }
}
