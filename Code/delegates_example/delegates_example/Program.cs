namespace delegates_example
{
    public delegate void calculation(int num1, int num2);
    public delegate void show();
    public delegate int calculation2(int num1);
    internal class Program
    {
        public static void show()
        {
            Console.WriteLine("This is show method");
        }

        public static int square(int a)
        {
            return a*a;
        }

        public static int cube(int a)
        {
            return (a*a*a);
        }
        private static void Addition(int a, int b)
        {
            int result = a + b;
            Console.WriteLine($"Addition of {a} and {b} is: {result}");
        }
        public static void Addition(int a)
        {
            int result = a;
            Console.WriteLine($"Value of a is: {result}");
        }
        public static void Subtraction(int a, int b)
        {
            int result = a - b;
            Console.WriteLine($"Subtraction of {a} and {b} is: {result}");
        }
        public static void Multiplication(int a, int b)
        {
            int result = a * b;
            Console.WriteLine($"Multiplication of {a} and {b} is: {result}");
        }
        public static void Division(int a, int b)
        {
            int result = a / b;
            Console.WriteLine($"Division of {a} and {b} is: {result}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("---------------------Single Cast Delegate-------------------");

            show dele_show = new show(show);
            dele_show();

            Console.WriteLine("---------------------Multiple Cast Delegate-------------------");

            calculation2 dele_mul = new calculation2(square);
            Console.WriteLine(dele_mul(3));
            dele_mul = cube;
            Console.WriteLine(dele_mul(5));

            calculation dele_add_obj = new calculation(Addition);
            calculation dele_sub_obj = new calculation(Subtraction);
            calculation dele_mul_obj = new calculation(Multiplication);
            calculation dele_div_obj = new calculation(Division);
            calculation dele_neW_obj = new calculation(Addition);
            //dele_neW_obj(0); it will give error because delegate should be same size of parameter which is pointed method haveing paramter size
            dele_add_obj.Invoke(20,10);
            
            //dele_add_obj = Subtraction;
            //dele_add_obj(20, 10);
            //OR
            dele_sub_obj(20, 10);
            //dele_add_obj = Multiplication;
            //dele_add_obj(20, 10);
            //OR
            dele_mul_obj(20, 10);
            //dele_add_obj = Division;
            //dele_add_obj(20, 10);
            //OR
            dele_div_obj(20, 10);

            //if you want to call evry method with one line use following:
            Console.WriteLine("--------------MultiCast Delegate-----------");
            calculation obj = new calculation(Addition);
            obj += Subtraction ;
            obj += Multiplication ;
            obj += Division ;
            obj(100, 50);
        }
    }
}