using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
    // Abstract class - cannot create object of abstract class but can create reference variable of abstract class.
    public abstract class Category 
    {
        public int categoryId { get; set; }
        public string categoryName { get; set; } = string.Empty;

        public void printDetails()
        {
            Console.WriteLine("Category Id is : " + categoryId + " and category name is : " + categoryName);
        }

        public abstract void setCategory(int num);
    }

    public class MobileCateggory : Category
    {
        public override void setCategory(int num)  // Override abstract method of base class
        {
            categoryId = num;
        }

    }
}
