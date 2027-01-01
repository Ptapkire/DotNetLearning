using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
    public class Person
    {
        public int personId { get; set; }

        public string personName { get; set; } = string.Empty;

        public virtual void PersonDetails()  // Runtime Polymorphism
        {
            Console.WriteLine("Id is :"+ personId + "and person name is :"+ personName);
        }

        // Compile time polymorphism  -- same method and same class but different parameters
        public void addNumbers(int num1, int num2)
        {
            var res = num1 + num2;
            Console.WriteLine("Addition of Two Numbers: " + res);
        }

        public void addNumbers(int num1, int num2, int num3)
        {
            var res = num1 + num2 + num3;
            Console.WriteLine("Addition of Three Numbers: " + res);
        }
    }

    public class MathTeacher : Person  // Inheritance
    {
        public string subject { get; set; } = string.Empty;

        public void printTeacherData()
        {
            Console.WriteLine("Person id is : "+ personId + " and person name is : "+ personName + " and subject is : "+ subject);
        }

        public override void PersonDetails() // Runtime Polymorphism - same method but different classes and different behaviour.
        {
            Console.WriteLine("Id is :" + personId + "and person name is :" + personName);
        }
    }
}
