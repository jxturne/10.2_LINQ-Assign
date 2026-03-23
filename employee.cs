using System;
using System.Collections.Generic;
using System.Text;

namespace _10._2_LINQ_Assign
{
    public class employee
    {
        public string fName { get; set; }

        public string lName { get; set; }

        public int age { get; set; }
        public double salary { get; set; }


        public employee()
        {



            List<employee> employees = new List<employee>
    {
        new employee { fName = "John", lName = "Doe", age = 30, salary = 50000 },
        new employee { fName = "Jane", lName = "Smith", age = 25, salary = 60000 },
        new employee { fName = "Bob", lName = "Johnson", age = 35, salary = 55000 },
        new employee { fName = "Alice", lName = "Williams", age = 28, salary = 70000 },
        new employee { fName = "Charlie", lName = "Brown", age = 40, salary = 45000 }
    };
        }
    }
}
