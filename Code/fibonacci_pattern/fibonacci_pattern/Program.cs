namespace fibonacci_pattern
{
    internal class Program
    {
        public void fibpattern()
        {
            int num;
            Console.WriteLine("Enter any number: ");
            num = int.Parse(Console.ReadLine());
            for (int i = 1; i < num; i++)
            {
                int a = 0;
                int b = 1;
                Console.Write(b + "\t");
                for (int j = 1; j < i; j++)
                {
                    int c = a + b;
                    Console.Write(c + "\t");
                    a = b;
                    b = c;
                }
                Console.WriteLine("\n");
            }
        }

        public void numberPattern()
        {
            int num;
            Console.WriteLine("Enter any number:");
            num = int.Parse(Console.ReadLine());
            int i, j, k;
            for (i = 1; i < num; i++)
            {
                Console.Write(" ");
            }
            for (j = 1; j <= i; j++)
            {
                Console.Write(j);

                for (k = 1; k < j; k++)
                {
                    Console.Write(" "+ k);
                }
            }
            j--;

            Console.WriteLine("\n");
        }
        static void Main(string[] args)
        {
            Program p;
            p = new Program();
            //p.fibpattern();
            p.numberPattern();
        }
    }
}