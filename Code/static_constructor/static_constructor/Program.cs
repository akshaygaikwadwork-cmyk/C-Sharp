namespace static_constructor
{
    class abc
    {
        private static int id = 34;
        private static string name = "Akshay";
        public static int Id
        {
            get
            {
                return id;
            }
        }
        public void display()
        {
            Console.WriteLine("These statement written before static constructor");
        }

        public abc()
        {
            Console.WriteLine("These public constructor statement called and write before static constructor");
        }
        static abc()
        {
            Console.WriteLine("These statement called from static constructor.");
        }


        public static void print()
        {
            Console.WriteLine("Test.id = " + id);
        }

    }


    class calculation
    {
        int a;
        static int b;
        public calculation()
        {
            a = 20;
        }

        static calculation()
        {
            b = 50;
        }

        public void increment()
        {
            a++;
            b++;    
        }

        public void showIncrVal()
        {
            Console.WriteLine("a: "+ a + " b: " + b);
        }
    }

    public static class staticclassEx 
    {
        public static int a = 1;

        public static void sum(int a, int b)
        {
            Console.WriteLine("{0} + {1} = {2}",a,b,a+b);
        }

    }

    //Note  - theses will give an error because staic class cannot be inherit
    //public class Child : staticclassEx
    //{

    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            abc obj = new abc();
            abc obj1 = new abc();
            obj.display();

            abc.print();
            abc.print();
            Console.WriteLine(abc.Id);
            Console.WriteLine(abc.Id);

            Console.WriteLine("this is static class variable: "+staticclassEx.a);
            staticclassEx.sum(3,4);
            // Note - static constructor called only once time before the non-static members... 

            calculation cobj = new calculation();
            cobj.increment();
            cobj.showIncrVal();
            cobj.increment();
            cobj.showIncrVal();

            calculation cobj2 = new calculation();
            cobj2.increment();
            cobj2.showIncrVal();
            cobj2.increment();
            cobj2.showIncrVal();

            //Notice the a and b increment value [remmeber static constructor calls only once that's why a, b value is same in static constructor]
        }
    }
}