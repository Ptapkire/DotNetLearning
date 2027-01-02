using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetLearning
{
   // Interface - cannot create object of interface but can create reference variable of interface.
   // Can not initialize any variable or implementation of fun in interface but can declare property or fun declaration in interface.
    public interface IPaymentMode 
    {
        public int paymentId { get; set; }

        public void printDetails();
       
    }
    public class PaytmPaymentMode : IPaymentMode 
    {
        public int paymentId { get; set; }
        public void printDetails()
        {
            Console.WriteLine("Payment Id is : " + paymentId);
        }
    }
}
