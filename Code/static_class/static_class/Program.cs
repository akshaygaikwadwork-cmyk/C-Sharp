namespace static_class
{
    public static class abc
    {
        //public int num1; it will give you error because in static class propeties/method also be static
        public static int check(int a)
        {
            if (a > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }

    public class another
    {
        public void result()
        {
            try
            {
                int a = 0;
                Console.WriteLine("Please enter any number: ");
                int num1 = Convert.ToInt32(Console.ReadLine());
                a = abc.check(num1);
                if (a > 0)
                {
                    Console.WriteLine("Entered number is positive");
                }
                else
                {
                    Console.WriteLine("Entered number is negative or zero");
                }
            }
            catch (Exception e)
            {
                if (e.Message.Contains("Input string was not in a correct format"))
                {
                    string msg = "Please enter only numeric value";
                    Console.WriteLine(msg);
                }
            }

        }
    }

    public static class TempratureConverter
    {

        public static double CelsiusToFahrenhit(string tempToCelsius)
        {
            try
            {
                double celsius = Double.Parse(tempToCelsius);
                double fahrenhit = (celsius * 9 / 5) + 32;
                return fahrenhit;
            }
            catch (Exception e)
            {
                if (e.Message.Contains("Input string was not in a correct format"))
                {
                    string msg = "Please enter only numeric value";
                    Console.WriteLine(msg);
                }
            }
            return 0;
        }

        public static double FahrenhitToCelsius(string tempToFehrenhit)
        {
            try
            {
                double fahernhit = Double.Parse(tempToFehrenhit);
                double celsius = (fahernhit - 32) * 5 / 9;
                return celsius;
            }
            catch (Exception e)
            {
                if (e.Message.Contains("Input string was not in a correct format"))
                {
                    string msg = "Please enter only numeric value";
                    Console.WriteLine(msg);
                }
            }
            return 0;
        }


    }


    internal class Program
    {
        int x = 100;
        static int y = 200;
        static void add()
        {
            Program obj = new Program();
            Console.WriteLine("Sum of 100 and 200 is :" + (obj.x + y));
            Console.WriteLine("Sum of 100 and 200 is :" + (obj.x + Program.y));
        }
        void mul()
        {
            Console.WriteLine("Multiplication of 100 and 200 is :" + (this.x * Program.y));
            Console.WriteLine("Multiplication of 100 and 200 is :" + (x * y));
        }
        static void Main(string[] args)
        {
            //Ex 1
            another obj = new another();
            obj.result();

            //Ex 2
            // Main method is a static method
            // ADD() method is a static method
            // Statid to Static 
            // we can call the add method directly or through class name
            Program.add(); //Calling Add Method using Class Name
            add(); //Calling Add Method Directly
                   // Mul() method is a Non-Static method
                   // We can call the non-static method using object only from a static method
                   // Static to Non-Static
            Program obj1 = new Program();
            obj1.mul(); //Calling Mul Method using Instance


            //Ex 3

            Console.WriteLine("Please select the convertor direction");
            Console.WriteLine("1. From Celsius to Fahrenheit.");
            Console.WriteLine("2. From Fahrenheit to Celsius.");
            Console.Write(":");
            string selection = Console.ReadLine();
            double F, C = 0;
            switch (selection)
            {
                case "1":
                    Console.Write("Please enter the Celsius temperature: ");
                    F = TempratureConverter.CelsiusToFahrenhit(Console.ReadLine());
                    Console.WriteLine("Temperature in Fahrenheit: {0:F2}", F);
                    break;
                case "2":
                    Console.Write("Please enter the Fahrenheit temperature: ");
                    C = TempratureConverter.FahrenhitToCelsius(Console.ReadLine());
                    Console.WriteLine("Temperature in Celsius: {0:F2}", C);
                    break;
                default:
                    Console.WriteLine("Please select a convertor.");
                    break;
            }
            // Keep the console window open in debug mode.
            Console.WriteLine("Press any key to exit.");

        }
    }
}