namespace Seald_Class
{

    class A
    {
        public void print()
        {
            Console.WriteLine("This is method from parent class");
        }
    }

    class B : A
    {
        public new void print()
        {
            //base.print();
            Console.WriteLine("This is method from child class");
        }
    }

    sealed class C
    {
        public void print()
        {
            Console.WriteLine("This is from sealed class");
        }
    }

    //class D : C  it will give an error because sealed class cannot inheriated by any class
    //{
    //    public void print()
    //    {
    //        Console.WriteLine("This is from class D");
    //    }
    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            B obj = new B();
            obj.print();
            //((A)obj).print();
        }
    }
}