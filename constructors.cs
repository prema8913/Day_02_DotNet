using System;

namespace Constructors
{
    public class MyClass
    {
        // Parameterless constructor
        public MyClass()
        {
            Console.WriteLine("This is parameterless ctor of MyClass");
        }

        // Static constructor (runs once before any object is created)
        static MyClass()
        {
            Console.WriteLine("This is static ctor of MyClass");
        }

        // Parameterized constructor
        public MyClass(string name)
        {
            Console.WriteLine($"This is parameterized ctor of MyClass, Name is {name}");
        }

        // Private constructor
        private MyClass(int n1, int n2)
        {
            Console.WriteLine("This is Private ctor of MyClass");
            Console.WriteLine($"Sum is {n1 + n2}");
        }

        // Method
        public void Add()
        {
            // Creating object using private constructor inside the same class is allowed
            MyClass obj3 = new MyClass(12, 43);
            Console.WriteLine("This is Add method of MyClass");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();   // Calls parameterless ctor
            obj.Add();

            MyClass obj2 = new MyClass("Koushik");  // Calls parameterized ctor
            obj2.Add();
        }
    }
}