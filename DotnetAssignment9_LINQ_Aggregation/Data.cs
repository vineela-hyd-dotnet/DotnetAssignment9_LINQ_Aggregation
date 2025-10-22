using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotnetAssignment9_LINQ_Aggregation
{
    public class Data
    {
        public static List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 60000, Age = 30 },
            new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 75000, Age = 28 },
            new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 80000, Age = 35 },
            new Employee { Id = 4, Name = "Diana", Department = "IT", Salary = 72000, Age = 26 },
            new Employee { Id = 5, Name = "Ethan", Department = "HR", Salary = 58000, Age = 40 },
            new Employee { Id = 6, Name = "Fiona", Department = "Finance", Salary = 82000, Age = 38 }
        };
    }
}
