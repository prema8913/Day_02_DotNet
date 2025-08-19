namespace AccessModifier2
{
    using AccessModifier1;

    class MyClass3 : MyClass
    {
        public void Test()
        {
            Age = 23; // ✅ Allowed (protected member accessible in derived class)
            Console.WriteLine("Age is {0}", Age);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj1 = new MyClass();
            obj1.Display();

            MyClass3 obj3 = new MyClass3();
            obj3.Test();
        }
    }
}