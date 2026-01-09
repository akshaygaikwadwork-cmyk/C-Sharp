using System.Collections;
using System.Diagnostics;

namespace SortedListExample
{
    internal class Program
    {
        private static void GenericListPerformance()
        {
            var genList = new List<int>() {
        10,
        100,
        13,
        19,
        14,
        100,
        99
    };
            var nonGenList = new ArrayList() {
        10,
        100,
        13,
        19,
        14,
        100,
        99
    };
            var stWatch = Stopwatch.StartNew();
            genList.Sort();
            stWatch.Stop();
            Console.WriteLine("Generic List sorting " + stWatch.Elapsed.TotalMilliseconds.ToString());
            stWatch = Stopwatch.StartNew();
            nonGenList.Sort();
            stWatch.Stop();
            Console.WriteLine("Non Generic List sorting " + stWatch.Elapsed.TotalMilliseconds.ToString());
        }
        static void Main(string[] args)
        {
            //SortedList NonGenericSortedList = new SortedList();

            //NonGenericSortedList.Add(1, "Burger");

            //NonGenericSortedList.Add(2, "Soda");

            //NonGenericSortedList.Add(3, "Fries");

            //NonGenericSortedList.Add(4, "Rings");

            //foreach (DictionaryEntry d in NonGenericSortedList)

            //{

            //    Console.WriteLine(d.Key + " " + d.Value);

            //}

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(string.Format("<--------Call Number {0} -------->", i));
                GenericListPerformance();
                Console.WriteLine();
            }
        }
    }
}
