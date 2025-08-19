using System;

namespace Indexers
{
    internal class Employee
    {
        public int EmpID { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
    }

    internal class EmployeeUtility
    {
        private Employee[] employees;

        public EmployeeUtility()
        {
            employees = new Employee[4];

            employees[0] = new Employee() { EmpID = 111, Name = "Koushik", Salary = 12345 };
            employees[1] = new Employee() { EmpID = 222, Name = "Karthik", Salary = 23453 };
            employees[2] = new Employee() { EmpID = 333, Name = "Kalyani", Salary = 34564 };
            employees[3] = new Employee() { EmpID = 444, Name = "Kiran", Salary = 34567 };
        }

        public void ViewAllEmployees()
        {
            Console.WriteLine("\nEmployee Details");
            Console.WriteLine("EmpID\tName\t\tSalary");

            foreach (Employee e in employees)
            {
                Console.WriteLine($"{e.EmpID}\t{e.Name}\t{e.Salary}");
            }
        }

        // Indexer to get/set employee name using EmpID
        public string this[int id]
        {
            get
            {
                foreach (Employee e in employees)
                {
                    if (e.EmpID == id)
                        return e.Name;
                }
                return string.Empty; // return empty if not found
            }
            set
            {
                foreach (Employee e in employees)
                {
                    if (e.EmpID == id)
                    {
                        e.Name = value;
                        break;
                    }
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeUtility utility = new EmployeeUtility();

            // Display all employees
            utility.ViewAllEmployees();

            // Access employee via indexer
            Console.WriteLine("\nName of EmpID 222: {0}", utility[222]);

            // Modify employee name using indexer
            utility[222] = "Abcdef";

            // Verify change
            Console.WriteLine("\nAfter updating name:");
            utility.ViewAllEmployees();

            // Read again via indexer
            string name = utility[222];
            Console.WriteLine("\nName is {0}", name);

            Console.ReadLine();
        }
    }
}