using System;

namespace Inheritance
{
    public class MyClass1
    {
        public static string name;

        public MyClass1(int n1)
        {
            Console.WriteLine("This is ctor of MyClass1");
        }

        public void Test()
        {
            Console.WriteLine("This is test method of MyClass1");
        }
    }

    public class MyClass2 : MyClass1
    {
        public MyClass2(int a) : base(a)
        {
            Console.WriteLine("This is ctor of MyClass2");
        }

        public void Print()
        {
            Console.WriteLine("This is Print method of MyClass2");
        }
    }

    public class MyClass3 : MyClass1
    {
        public MyClass3(int b) : base(b)
        {
            Console.WriteLine("This is ctor of MyClass3");
        }

        public void View()
        {
            Console.WriteLine("This is View method of MyClass3");
        }
    }

    public sealed class MyClass4 : MyClass3
    {
        public MyClass4(int k) : base(k)
        {
            Console.WriteLine("This is ctor of MyClass4");
        }

        public void Show()
        {
            Console.WriteLine("This is Show method of MyClass4");
        }
    }

    // ❌ Multiple inheritance not allowed in C#
    // public class MyClass5: MyClass2, MyClass3
    // ❌ Can't inherit from sealed class
    // public class MyClass5: MyClass4

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass4 obj4 = new MyClass4(25);
            MyClass1.name = "abcd"; // static field accessed via class name
            obj4.View();   // from MyClass3
            obj4.Show();   // from MyClass4

            MyClass2 obj2 = new MyClass2(45);
            obj2.Print();  // from MyClass2
        }
    }
}