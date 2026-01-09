namespace DelegatePractice
{
    public delegate void Show();
    public delegate double Calculate(int num1, int num2);
    public delegate void Result (double num1);
    internal class Program
    {
        public void message()
        {
            Console.WriteLine("This is message method");
        }

        public double Addition(int n1, int n2)
        {
            return n1 + n2;
        }

        public double Subtraction(int n1, int n2)
        {
            return n1 - n2;
        }

        public double Multiplication(int n1, int n2)
        {
            return n1 * n2;
        }

        public double Divide(int n1, int n2)
        {
            return n1 / n2;
        }

        public void result(double n)
        {
            Console.WriteLine($"The result is: {n}\n");
        }

        static void Main(string[] args)
        {
            Program obj = new Program();
            Show delShow = new Show(obj.message);

            Result delResult = new Result(obj.result);
            double result;
            
            Calculate delCalculate = new Calculate(obj.Addition);
            result = delCalculate(6, 3);
            delResult(result);
            delCalculate = new Calculate(obj.Subtraction);
            result = delCalculate(6, 3);
            delResult(result);
            delCalculate = new Calculate(obj.Multiplication);
            result = delCalculate(6, 3);
            delResult(result);
            delCalculate = new Calculate(obj.Divide);
            result = delCalculate(6, 3);
            delResult(result);
        }
    }
}
