namespace sealed_class
{
    public sealed class abc
    {
        public static int a = 20;

        public static void display()
        {
            Console.WriteLine("this is static method from sealed class");
        }
        public void show() {
            Console.WriteLine("this method from sealed class");
        }

        //Note - it will give eror because if use virtual then we must override as well in another but our class is sealed so it's not possible
        //public virtual void displ()
        //{
        //    Console.WriteLine("this is example");
        //}
    }

    //Note- you cannot inherit the sealed class
    //public class efg : abc 
    //{

    //}

    //Sealed method
    class parent
    {
        public virtual void display()
        {
            Console.WriteLine("This is virtual method from parent class");
        }
    }

    class child1 : parent
    {
        public sealed override void display()
        {
            Console.WriteLine("This is override method from child1 class");
        }
    }

    class child2 : child1
    {
        // Note - it will give error because parent class method is sealed so it cannot use in another class
        //public override void display() 
        //{
        //    Console.WriteLine("This is overide method from child2 class");
        //}
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Sealed class example
            abc.display();
            Console.WriteLine(abc.a);
            
            abc obj = new abc();
            obj.show();


            //Sealed method example
            parent p = new parent();
            parent p1 = new child1();
            child2 p2 = new child2();
            p.display();
            p1.display();
            p2.display();
        }
    }
}