namespace privateConstructorExample
{
    internal class Program
    {
        private Program()
        {
            
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            MyClass.CreateInstance();
        }
    }

    public class MyClass
    {
        public static int a;
        private MyClass()
        {
        }
        public static void CreateInstance()
        {
            MyClass instance = new MyClass();
            Console.WriteLine();
        }
    }
}
