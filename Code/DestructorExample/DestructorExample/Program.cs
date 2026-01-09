namespace DestructorExample
{
    class DestructorDemo
    {
       
        //public DestructorDemo()
        //{
        //    Console.WriteLine("Constructor Object Created");
        //}
        ~DestructorDemo()
        {
            string type = GetType().Name;
            //Console.WriteLine($"Object {type} is Destroyed");
            System.Diagnostics.Trace.WriteLine($"Object {type} is Destroyed");
        }
    }


    internal class Program
    {
        ~Program()
        {
            //Console.WriteLine("Object is Destroyed");
            System.Diagnostics.Trace.WriteLine("Object is Destroyed");
        }
        static void Main(string[] args)
        {
            DestructorDemo obj1 = new DestructorDemo();
            Program obj2 = new Program();
            //Making obj1 for Garbage Collection
            //obj1 = null;

            //obj1 = null;
            //obj2 = null;
            //GC.Collect();
            Console.ReadKey();
        }
    }
}
