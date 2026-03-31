using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators_Assignment
{
   public class Employee: Person
    {
        public int Id { get; set; } // Employee class inherits from Person class and has an additional property Id

        public static Employee operator +(Employee employee, Employee employee2)// Overloading the + operator to combine two Employee objects
        {
            Employee newEmployee = new Employee(); // Create a new Employee object to hold the combined values
            newEmployee.firstName = employee.firstName + " " + employee2.firstName; // Combine the first names of the two Employee objects and assign it to the new Employee object
            newEmployee.lastName = employee.lastName + " " + employee2.lastName; // Combine the last names of the two Employee objects and assign it to the new Employee object
            newEmployee.Id = employee.Id + employee2.Id; // Combine the Ids of the two Employee objects and assign it to the new Employee object
            return newEmployee; // Return the new Employee object that contains the combined values of the two Employee objects
        }




    }
}
