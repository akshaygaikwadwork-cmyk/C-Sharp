using Microsoft.Win32.SafeHandles;
using System.Threading.Channels;

namespace inheritance_practice
{

    class parent1
    {
        public void display()
        {
            Console.WriteLine("This is parent1 class method");
        }
    }

    class parent2
    {
        void display2()
        {
            Console.WriteLine("This is parent2 class method");
        }
    }

    class child1 : parent1
    {
        void display3()
        {
            Console.WriteLine("This is parent3 class method");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            child1 obj = new child1();
            obj.display(); // note if i use static keyword with display method then name not showing automatic after dot.
        }
        
    }
}