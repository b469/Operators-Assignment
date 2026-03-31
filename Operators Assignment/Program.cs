using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators_Assignment
{
    public class Program
    {
        static void Main(string[] args)
        {
            Employee employee;

            Employee employee1 = new Employee() { firstName = "Carlos", lastName = "Gonzales", Id = 1 };
            employee1.SayName();
            Employee employee2 = new Employee() { firstName = "Maria", lastName = "Rodriguez", Id = 2 };

            employee = employee1 + employee2;

            Console.ReadLine();
        }
    }
}
