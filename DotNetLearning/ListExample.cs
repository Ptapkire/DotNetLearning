using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
    // List and IF else and for loop and foreach loop example.
    public class ListExample
    {
        List<string> cityList = new List<string> { "Delhi", "Mumbai", "Chennai", "Kolkata" };

        List<int> numberList = new List<int> { 1, 2, 3, 4, 5 };
        
        List<string> stateList = new List<string>();

        // List of custom objects - to store multiple data of same type in a single list.
        List<EcomCategory> categoryList = new List<EcomCategory>
        {
            new EcomCategory { catId = 1, catName = "Electronics" },
            new EcomCategory { catId = 2, catName = "Clothing" },
            new EcomCategory { catId = 3, catName = "Home Appliances" },
            new EcomCategory { catId = 4, catName = "Books" },
            new EcomCategory { catId = 5, catName = "Sports" }
        };

        public bool checkEven(int num)
        {
            if(num % 2 == 0)
                return true;
            else
                return false;
        }

        public void printCityList()
        {
            for(int i = 0; i< cityList.Count; i++)  // Count is used to get the total number of elements in the list.
            {
                Console.WriteLine("City List : "+ cityList[i]);
            }
        }

        public void printCategoryList()
        {
            foreach (var item in categoryList)
            {
                Console.WriteLine("Category Id: " + item.catId + ", Category Name: " + item.catName);
            }
        }


        public void addState()
        {
            stateList.Add("Uttarpradesh");
            stateList.AddRange(new string[] { "Bihar", "Odisha", "West Bengal", "Maharashtra" });

            categoryList.Add(new EcomCategory { catId = 6, catName = "Toys" });

            var bluetoothCategory = new EcomCategory
            {
                catId = 33,
                catName = "bluetooth headset"
            };
            categoryList.Add(bluetoothCategory);

        }

        public void removeState()
        {
            stateList.Remove("Bihar");
            stateList.RemoveAt(2);
            stateList.RemoveRange(1, 2);
            var totalStates = stateList.Count;

        }
    }

    public class EcomCategory
    {
        public int catId { get; set; }
        public string catName { get; set; } = string.Empty;

    }
        
}
