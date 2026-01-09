namespace class_practice
{
    class abc
    {
        int a;
        public abc()
        {
            Console.WriteLine("This is from abc constructo");
        }

        abc aobj = new abc();
    } 

    public class def
    {
        public int i;
        public def()
        {
            Console.WriteLine("this is from def constructor");
        }

        def obj = new def();
        
    }

    //private class calculate
    //{
    //    public int i;

    //    public fgh()
    //    {
    //        Console.WriteLine("this is from fgh constructor");
    //    }
    //}
    internal class Program
    {
        public Program()
        {
            Console.WriteLine("This is from constructor");
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            
        }
    }
}