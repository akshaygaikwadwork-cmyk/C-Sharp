using System.Linq;

namespace AEIOUContainsCheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] arrList = { "Akshay", "Vinay", "Vijay", "Ritik" };
            int[] list = new int[5];//{1 : a, 2 : e, 3 : i, 4 : o, 5 : u}

            foreach (string i in arrList)
            {
                foreach (char j in i.ToLower())
                {
                    switch (j)
                    {
                        case 'a':
                            list[0]++;
                            break;
                        case 'e':
                            list[1]++;
                            break;
                        case 'i':
                            list[2]++;
                            break;
                        case 'o':
                            list[3]++;
                            break;
                        case 'u':
                            list[4]++;
                            break;
                    }
                }
            }

            Console.WriteLine("Count of 'a': " + list[0]);
            Console.WriteLine("Count of 'e': " + list[1]);
            Console.WriteLine("Count of 'i': " + list[2]);
            Console.WriteLine("Count of 'o': " + list[3]);
            Console.WriteLine("Count of 'u': " + list[4]);

        }
    }
}
