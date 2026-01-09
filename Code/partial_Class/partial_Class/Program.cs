namespace partial_Class
{
    public partial class partialClass
    {
        private partial void partialMethod();

        private partial void partialMethod()
        {
            Console.WriteLine("Partial PartialMethod  Invoked");
        }

        //It will give error
        //private partial void partmeth()
        //{
        //    Console.WriteLine("This is second partial method");
        //}

        //Note - partial methodmust have return type with void only
        public void publicMethod()
        {
            //partialMethod();
            Console.WriteLine("Public Method Invoked");
            partialMethod();
        }

    }

    public partial class partialClass
    {
        private partial void partialMethod(int v); // note if i comment this then it will show an error because delaration is compulsory
        private partial void partialMethod(int v)
        {
            Console.WriteLine("Partial PartialMethod  Invoked");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            partialClass obj = new partialClass();
            obj.publicMethod(); 
        }
    }
}