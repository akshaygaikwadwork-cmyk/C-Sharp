namespace objectAddition
{
    internal class Program
    {
        static void Main(string[] args)
        {
            object a = 10;
            object b = 20;
            object c = (int)a + (int)b;
            Console.WriteLine(c);
        }
    }
}
