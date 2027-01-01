using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace DotNetLearning
{
    public class Product
    {
        public int productId { get; set; }

        public string productName { get; set; } = string.Empty;

        public void setProductDetails(int id, string name)
        {
            // we are storing the object data into class variable.
            productId = id;
            productName = name;
        }

        public string getProductName()
        {
            var res = productId + "-" + productName;
            return res;
        }


    }
}
