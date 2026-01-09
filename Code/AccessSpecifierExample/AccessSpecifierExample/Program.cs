namespace AccessSpecifierExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nAccess Specifier Example\n\n");
            Console.WriteLine("---Public Access Specifire---");
            publicExample obj = new publicExample();
            obj.Id = 101;
            obj.Show();

            Console.WriteLine("\n\n");

            Console.WriteLine("---Private Access Specifire---");

            privateExample obj1 = new privateExample();
            // The following lines would cause a compile-time error because 'salary' and 'CalculateTax' are private members.
            // obj1.salary = 50000; // Error: 'privateExample.salary' is inaccessible due to its protection level
            // obj1.CalculateTax(); // Error: 'privateExample.CalculateTax()' is inaccessible due to its protection level

            Console.WriteLine("\n\n");

            Console.WriteLine("----Protected Access Specifire---");
            protectedChaildClass cobj = new protectedChaildClass();
            cobj.Display();

            Console.WriteLine("\n\n");

            Console.WriteLine("----Internal Access Specifire---");
            internalExample iobj = new internalExample();
            iobj.Generate();

            Console.WriteLine("\n\n");

            Console.WriteLine("----Protected Internal Access Specifire---");
            protectedInternalExample piobj = new protectedInternalExample();
            piobj.score = 95;
            Console.WriteLine("Score: " + piobj.score);

            Console.WriteLine("\n\n");

            Console.WriteLine("----Private Protected Access Specifire---");
            privateprotectedExample ppobj = new privateprotectedExample();
            

        }
    }
}
