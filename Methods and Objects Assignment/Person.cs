using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods_and_Objects_Assignment
{
    public class Person //A clall call Person
    {
        // Add two properties,each data type string
        //one called FirsName. the other LastName
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Void method, taking no parameters
        public void SayName()
        {
            Console.WriteLine("Name:  " + this.FirstName + "  " + this.LastName);

        }




    }
}
