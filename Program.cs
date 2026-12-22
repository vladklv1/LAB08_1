using System;
using System.Security.Principal;
using LAB08_1;

namespace LAB08_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department department = new Department("IT Department");
            Console.WriteLine($"Department name: {department.Name}");
            Console.WriteLine();

            Worker w1 = new Worker(
                "Guiseppe Leonardi",
                new DateTime(1990, 6, 12),
                new DateTime(2013, 5, 6),
                23
            );

            Worker w2 = new Worker(
                "Worker 2",
                new DateTime(1980, 6, 12),
                new DateTime(2018, 5, 6),
                15
            );

            Programmer p1 = new Programmer(
                "Alison Krause",
                new DateTime(1990, 6, 12),
                new DateTime(2013, 5, 6),
                Level.MIDDLE
            );

            Programmer p2 = new Programmer(
                "Alex Dunlop",
                new DateTime(1995, 3, 12),
                new DateTime(2019, 5, 6),
                Level.SENIOR
            );

            Manager m1 = new Manager(
                "Ritchy Mitchell",
                new DateTime(1995, 3, 12),
                new DateTime(2019, 5, 6),
                12,
                true
            );

            Console.WriteLine("=== Adding employees ===");
            Console.WriteLine(department.AddEmployee(w1));   
            Console.WriteLine(department.AddEmployee(w2));   
            Console.WriteLine(department.AddEmployee(p1));   
            Console.WriteLine(department.AddEmployee(p2));   
            Console.WriteLine(department.AddEmployee(m1));   
            Console.WriteLine(department.AddEmployee(w1));   
            Console.WriteLine(department.AddEmployee(null)); 
            Console.WriteLine();

            Console.WriteLine("=== All employees ===");
            department.PrintEmployees();
            Console.WriteLine();

            Console.WriteLine("=== Counts ===");
            Console.WriteLine($"Total: {department.CountEmployees()}");
            Console.WriteLine($"Workers: {department.CountWorkers()}");
            Console.WriteLine($"Programmers: {department.CountProgrammers()}");
            Console.WriteLine($"Managers: {department.CountManagers()}");
            Console.WriteLine();

            Console.WriteLine("=== Salaries ===");
            Console.WriteLine($"Total salary: {department.CalculateTotalSalary()}");
            Console.WriteLine($"Average salary: {department.CalculateAverageSalary()}");
            Console.WriteLine();

            Console.WriteLine("=== Extremes and averages by type ===");
            Console.WriteLine($"Highest paid: {department.FindHighestPaidEmployee()}");
            Console.WriteLine($"Lowest paid: {department.FindLowestPaidEmployee()}");
            Console.WriteLine($"Average worker salary: {department.CalculateAverageSalaryByType("Worker")}");
            Console.WriteLine($"Average programmer salary: {department.CalculateAverageSalaryByType("Programmer")}");
            Console.WriteLine($"Average manager salary: {department.CalculateAverageSalaryByType("Manager")}");
            Console.WriteLine($"Average unknown-type salary: {department.CalculateAverageSalaryByType("Unknown")}");
            Console.WriteLine();

            Console.WriteLine("=== Find employee ===");
            Employee? found = department.FindEmployee(w1.ID);
            Console.WriteLine(found != null ? found.ToString() : "Employee not found");

            Employee? notFound = department.FindEmployee(9999);
            Console.WriteLine(notFound != null ? notFound.ToString() : "Employee not found");
            Console.WriteLine();

            Console.WriteLine("=== Remove employee ===");
            Console.WriteLine(department.RemoveEmployee(p1.ID));   
            Console.WriteLine(department.RemoveEmployee(9999));    
            Console.WriteLine();

            Console.WriteLine("=== After removal ===");
            department.PrintEmployees();
            Console.WriteLine($"Total employees: {department.CountEmployees()}");
            Console.WriteLine($"Total salary: {department.CalculateTotalSalary()}");
            Console.WriteLine($"Average salary: {department.CalculateAverageSalary()}");
            Console.WriteLine();

            Console.WriteLine("=== Empty department ===");
            Department empty = new Department("Empty Department");
            Console.WriteLine($"Total employees: {empty.CountEmployees()}");
            Console.WriteLine($"Total salary: {empty.CalculateTotalSalary()}");
            Console.WriteLine($"Average salary: {empty.CalculateAverageSalary()}");
            Console.WriteLine($"Highest: {empty.FindHighestPaidEmployee()}");
            Console.WriteLine($"Lowest: {empty.FindLowestPaidEmployee()}");
            Console.WriteLine($"Average worker salary: {empty.CalculateAverageSalaryByType("Worker")}");

            Department account = new Department("account");
            account.AddEmployee(m1)
            //в нескольких отделах не может быть один и тот же сотрудник

            Console.ReadKey();
        }
    }
}