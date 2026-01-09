namespace Default_Constructor
{

    public class defaultconst
    {
        public defaultconst()
        {
            Console.WriteLine("This is Default Constructor");
        }
    }

    class First
    {
        public int x = 103;
    }

    class Second
    {
        public int x;
    }

    class third
    {
        public int x;

        //Parameterized Explicit Constructor
        public third(int num)
        {
            this.x = num;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            defaultconst obj = new defaultconst();

            First first1 = new First();
            First first2 = new First();
            First first3 = new First();
            Console.WriteLine($"{first1.x} {first2.x} {first3.x}");

            Second second = new Second();
            Second second2 = new Second();
            Second second3 = new Second();
            Console.WriteLine($"{second.x} {second.x} {second.x}");

            third tobj = new third(100);
            third tobj1 = new third(300);
            third tobj2 = new third(400);
            Console.WriteLine($"{tobj.x} {tobj1.x} {tobj2.x}");

        }
    }
}