using System.Threading.Channels;

namespace private_constructor
{

    class abc
    {
        //parameterised constructor
        //public abc(int a, int b)
        //{
        //    Console.WriteLine("The addition of {0} + {1} is: {2}", a, b, a + b);
        //}

        //private constructor
        private abc()
        {
            Console.WriteLine("This is private constructor");
        }

        public void display()
        {
            Console.WriteLine("This is display method");
        }

        public static void dis()
        {
            Console.WriteLine("This is statis method from private constructor class example");
        }

        public class child : abc
        {
            public child()
            {
                Console.WriteLine("This is child class child constructor");
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //abc obj = new abc(1,2);
            //abc obj1 = new abc();
            //obj.display(); 

            abc.dis(); //

            abc.child childObj = new abc.child();
            childObj.display();
        }
    }



    //You cannot access because the private constructor it dosen't allow to access a class from outer class except itself class
    //class d : abc
    //{

    //}
    //note - if you add parameterise constructor then you can access the abc class and it's methods and properties..
    

    //Q.1  // why abc.dis() not calling inanother class

    class d
    {
        public void display()
        {
            Console.WriteLine("This is another 3rd class");
        }
        //abc a = new abc(2,3);
        
    }
}