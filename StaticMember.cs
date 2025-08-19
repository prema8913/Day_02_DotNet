using System;

namespace StaticMembers
{
    public class Employee
    {
        // Static property - common for all employees
        public static int OrgID { get; set; }

        // Instance properties
        public int EmpID { get; set; }
        public string Name { get; set; }

        // Method to display employee details
        public void DisplayEmployee()
        {
            Console.WriteLine($"{OrgID}\t{EmpID}\t{Name}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Assign value to static member
            Employee.OrgID = 666;

            // First employee
            Employee e1 = new Employee();
            e1.EmpID = 1;
            e1.Name = "Koushik";
            e1.DisplayEmployee();

            // Second employee
            Employee e2 = new Employee();
            e2.EmpID = 2;
            e2.Name = "Karthik";
            e2.DisplayEmployee();
        }
    }
}