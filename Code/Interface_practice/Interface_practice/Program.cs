namespace Interface_practice
{
    interface animal
    {
        public string displayName();
    }

    interface Icalculator
    {
        public int Result(int n1, int n2);
    }

    class SUM : Icalculator
    {
        public int Result(int n1, int n2)
        {
            return n1+n2;
        }
    }

    class MUL : Icalculator
    {
        public int Result(int n1, int n2)
        {
            return n1 * n2;
        }
    }

    class SUB : Icalculator
    {
        public int Result(int n1, int n2)
        {
            return n1 - n2;
        }
    }




    public class Dog : animal
    {
        public string displayName()
        {
            return "This animal is Dog";
        }
    }

    public class Moneky : animal
    {
        public string displayName()
        {
            return "This animal is Monkey";
        }
    }

    public class Tiger : animal
    {
        public string displayName()
        {
            return "This animal is Tiger";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            animal d = new Dog();
            animal m = new Moneky();
            animal t = new Tiger();
            Console.WriteLine(d.displayName());
            Console.WriteLine(m.displayName());
            Console.WriteLine(t.displayName());

            Icalculator c1 = new SUM();
            Icalculator c2 = new MUL();
            Icalculator c3 = new SUB();
            Console.WriteLine(c1.Result(4,6));
            Console.WriteLine(c2.Result(4, 6));
            Console.WriteLine(c3.Result(78, 6));

            Console.WriteLine("This is END of the program");
        }
    }
}