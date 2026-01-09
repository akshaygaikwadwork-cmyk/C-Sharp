namespace abstractcllassexample
{

    public abstract class abstClass1
    {
        public void display()
        {
            Console.WriteLine("Hey this method from abstract class");
        }


        public abstract void test1();

        public static void test2()
        {
            Console.WriteLine("D");
        }
    }

    public interface inter1
    {
        public void test2()
        {
            Console.WriteLine("hey hi");
        }

        public void test3();
        public static void test1()
        {
            Console.WriteLine("D");
        }
    }

    public class Abc : abstClass1
    {
        public override void test1()
        {
            Console.WriteLine("This is overriding method of abtract method");
        }
    }

    public static class okkkk2
    {
        static okkkk2()
        {
            Console.WriteLine("this is static constructor");
        }
        public static void display()
        {
            Console.WriteLine("ok");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            okkkk2.display();
        }
    }
}
