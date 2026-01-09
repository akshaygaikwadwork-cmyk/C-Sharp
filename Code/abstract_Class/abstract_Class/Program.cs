namespace abstract_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //parent pobj = new parent();

            //Child class object
            child cobj = new child();
            cobj.Add(3, 2);
            cobj.Sub(3, 2);
            cobj.Mul(3, 2);
            cobj.Div(3, 2);
            cobj.Mod(3, 2);

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Parent class object");
            Console.WriteLine("--------------------------------------------------");

            //Parent class object
            parent obj = cobj;
            obj.Add(3, 2);
            obj.Sub(3, 2);
            obj.Mul(3, 2);
            obj.Div(3, 2);
            //obj.Mod(3, 4); //It will give an error because this available in only childnot in abstract parent class


            

        }
    }

    public abstract class parent
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($"Addition of {x} and  {y} is : {x+y}");
        }
        public void Sub(int x, int y)
        {
            Console.WriteLine($"Subtraction of {x} and  {y} is : {x - y}");
        }

        public abstract void Mul(int x, int y);

        public void Mul()
        {

        }
        public abstract void Div(int x, int y);

    }

    public class child : parent
    {
        public override void Mul(int x, int y)
        {
            Console.WriteLine($"Multiplication of {x} and {y} is: {x*y}");
        }
        public override void Div(int x, int y)
        {
            Console.WriteLine($"Division of {x} and {y} is: {x / y}");
        }

        public void Mod(int x, int y)
        {
            Console.WriteLine($"Modulous of {x} and {y} is: {x % y}");
        }
    }
}