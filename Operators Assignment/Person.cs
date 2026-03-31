using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators_Assignment
{
 public class Person // Person class with properties firstName and lastName, and a method SayName to print the full name
    {
        public string firstName { get; set; } // Property for the first name of the person
        public string lastName { get; set; } // Property for the last name of the person

        public void SayName() // Method to print the full name of the person
        {
            Console.WriteLine("My name is " + firstName + " " + lastName); // Print the full name of the person to the console
        }



    }
}
