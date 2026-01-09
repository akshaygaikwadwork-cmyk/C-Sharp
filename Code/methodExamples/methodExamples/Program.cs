using System.ComponentModel;

namespace methodExamples
{
    internal class Program
    {
        int num;
        string name;
        int age;

        public Program(int n, string nm, int a)
        {
            this.num = n;
            this.name = nm;
            this.age = a;
        }

        public void Display()
        {
            Console.WriteLine("Num: " + num);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
        }

        public int GetAge() {
            return age;
        }

        public string GetName() {
            return name;
        }

        public int GetNum() {
            return num;
        }


        static void Main(string[] args)
        {
            Program p = new Program(1, "Alice", 30);

            Console.WriteLine("1st way to print: \n");

            Console.WriteLine(p.num);
            Console.WriteLine(p.name);
            Console.WriteLine(p.age);


            Console.WriteLine("\n\n2nd way to print: \n");

            p.Display();

            Console.WriteLine(" \n\n 3rd way to print: \n");

            Console.WriteLine(p.GetNum());
            Console.WriteLine(p.GetName());
            Console.WriteLine(p.GetAge());

            Console.ReadKey();
        }
    }
}
