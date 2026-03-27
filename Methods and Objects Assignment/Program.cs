using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_and_Objects_Assignment
{
   public class Program
    {
        static void Main(string[] args)
        {
            //Initialize an Emplotee object 
            Employee luis = new Employee() {FirstName = "Sample", LastName = "Student" }; //Employee object with the first name and last name

            // Calling the superclass method 
            luis.SayName();
            Console.ReadLine();



        }
    }
}
