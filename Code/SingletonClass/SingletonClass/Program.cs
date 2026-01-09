namespace SingletonClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //SingletonClass obj1 = new SingletonClass();
            //obj1.PrintDetails("This message come from first singleton Object");

            //SingletonClass obj2 = new SingletonClass();
            //obj2.PrintDetails("This message come from first singleton Object");


            SingletonClass obj1 = SingletonClass.GetInstance;
            obj1.PrintDetails("This message come from first singleton Object");

            SingletonClass obj2 = SingletonClass.GetInstance;
            obj2.PrintDetails("This message come from first singleton Object");
        }
    }
}