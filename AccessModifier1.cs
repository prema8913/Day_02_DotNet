using System;

namespace AccessModifier1
{
    public class MyClass
    {
        // By default, fields are private in C#
        // So we must make Age 'protected' or 'public' to access in derived classes
        protected int Age;

        public void Display()
        {
            Console.WriteLine("This is Display method of MyClass");
            Console.WriteLine("Age is {0}", Age);
        }
    }

    public class MyClass2 : MyClass
    {
        public void DisplayAge()
        {
            Age = 24; // ✅ Correct assignment
            Console.WriteLine("Age is {0}", Age);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            // obj.Age = 35; ❌ Cannot access 'Age' directly (protected)
            obj.Display();

            MyClass2 obj2 = new MyClass2();
            obj2.DisplayAge();
        }
    }
}
