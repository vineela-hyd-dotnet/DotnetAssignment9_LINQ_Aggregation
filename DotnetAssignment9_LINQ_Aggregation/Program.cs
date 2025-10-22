using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotnetAssignment9_LINQ_Aggregation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("List of employees");
            Console.WriteLine($"Id\tName\tDept\tSalary\tAge");
            foreach (var item in Data.employees)
            {
                Console.WriteLine($"{item.Id}\t{item.Name}\t{item.Department}\t{item.Salary}\t{item.Age}");
            }


            var count = Data.employees.Count();
            Console.WriteLine("Total employees :" + count);


            var sum = Data.employees.Sum(e => e.Salary);
            Console.WriteLine("Total salary of employees : " + sum);



            var avg = Data.employees.Average(e => e.Salary);
            Console.WriteLine("Avg salary of all employees : " + avg);

            var minage = Data.employees.Min(e => e.Age);
            Console.WriteLine("Youngest Employ age : " + minage);

            var maxAge = Data.employees.Max(e => e.Age);
            Console.WriteLine($"Oldest employee age: {maxAge}");

            Console.WriteLine("\nDepartment-wise statistics:");
            var grouped = Data.employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    TotalEmployees = g.Count(),
                    AverageSalary = g.Average(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary),
                    TotalSalary = g.Sum(e => e.Salary)
                });

            Console.WriteLine("\nDepartment-wise statistics:");
            foreach (var dept in grouped)
            {
                Console.WriteLine($"{dept.Department} -> Count: {dept.TotalEmployees}, AvgSalary: {dept.AverageSalary}, MinSalary: {dept.MinSalary}, MaxSalary: {dept.MaxSalary}, TotalSalary: {dept.TotalSalary}");
            }
        }
        }
    }
