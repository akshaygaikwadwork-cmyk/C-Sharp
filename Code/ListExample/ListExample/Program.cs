using System.Collections;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace ListExample
{
    internal class Program
    {
        List<TimeSpan> list = new List<TimeSpan>();
        List<TimeSpan> list2 = new List<TimeSpan>();

        public Tuple<List<TimeSpan>, List<TimeSpan>> method()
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

            var a = stWatch.Elapsed;
            list.Add(a);

            stWatch.Stop();
            Console.WriteLine("Generic List sorting " + stWatch.Elapsed.TotalMilliseconds.ToString());
            stWatch = Stopwatch.StartNew();

            var b = stWatch.Elapsed;
            list2.Add(b);

            nonGenList.Sort();
            stWatch.Stop();
            Console.WriteLine("Non Generic List sorting " + stWatch.Elapsed.TotalMilliseconds.ToString());

            return new Tuple<List<TimeSpan>, List<TimeSpan>>(list, list2);
        }

        public Tuple<List<TimeSpan>, List<TimeSpan>> method2()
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

            int[] intArray2 = { 10,
        100,
        13,
        19,
        14,
        100,
        99
            };

            var stWatch = Stopwatch.StartNew();
            genList.Sort();

            var a = stWatch.Elapsed;
            list.Add(a);

            stWatch.Stop();
            Console.WriteLine("Generic List sorting " + stWatch.Elapsed.TotalMilliseconds.ToString());
            stWatch = Stopwatch.StartNew();
            intArray2.Order();

            var b = stWatch.Elapsed;
            list2.Add(b);

            stWatch.Stop();
            Console.WriteLine("Non Generic Array sorting " + stWatch.Elapsed.TotalMilliseconds.ToString());


            return new Tuple<List<TimeSpan>, List<TimeSpan>>(list, list2);
        }

        static void Main(string[] args)
        {
            Program obj = new Program();
            Console.WriteLine("List Vs ArrayList");
            Tuple<List<TimeSpan>, List<TimeSpan>> tupleObj = new Tuple<List<TimeSpan>, List<TimeSpan>>(new List<TimeSpan>(), new List<TimeSpan>());
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(string.Format("<--------Call Number {0} -------->", i));
                tupleObj = obj.method();
                Console.WriteLine();
            }
            TimeSpan ListTotalTime = new TimeSpan(0);
            foreach (var item in tupleObj.Item1)
            {
                ListTotalTime += item;
            }

            TimeSpan ArrayListTotalTime = new TimeSpan(0);
            foreach (var item in tupleObj.Item2)
            {
                ArrayListTotalTime += item;
            }

            TimeSpan interval = TimeSpan.FromMilliseconds(ListTotalTime.TotalMilliseconds / tupleObj.Item1.Count);
            TimeSpan interval2 = TimeSpan.FromMilliseconds(ArrayListTotalTime.TotalMilliseconds / tupleObj.Item2.Count);


            Console.WriteLine($"List Total time count is - {interval}");
            Console.WriteLine($"ArrayList Total time count is - {interval2}");

            Console.WriteLine();
            Console.WriteLine();
            Tuple<List<TimeSpan>, List<TimeSpan>> tupleObj2 = new Tuple<List<TimeSpan>, List<TimeSpan>>(new List<TimeSpan>(), new List<TimeSpan>());
            Console.WriteLine("List Vs Array");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(string.Format("<--------Call Number {0} -------->", i));
                tupleObj2 = obj.method2();
                Console.WriteLine();
            }

            TimeSpan ListTotalTime2 = new TimeSpan(0);
            foreach (var item in tupleObj2.Item1)
            {
                ListTotalTime2 += item;
            }

            TimeSpan ArrayListTotalTime2 = new TimeSpan(0);
            foreach (var item in tupleObj2.Item2)
            {
                ArrayListTotalTime2 += item;
            }

            TimeSpan interval3 = TimeSpan.FromMilliseconds(ListTotalTime2.TotalMilliseconds / tupleObj2.Item1.Count);
            TimeSpan interval4 = TimeSpan.FromMilliseconds(ArrayListTotalTime2.TotalMilliseconds / tupleObj2.Item2.Count);


            Console.WriteLine($"List Total time count is - {interval3}");
            Console.WriteLine($"ArrayList Total time count is - {interval4}");

            //List<int> list = new List<int>()
            //{
            //    8,6,9,56,89,99,99
            //};

            //foreach (int i in list)
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);
            //}

            //ArrayList list1 = new ArrayList();
            //{
            //    list1.Add(1);
            //    list1.Add("Aksahy");
            //    list1.Add("Aksahy");
            //    list1.Add("PRankaj");
            //}
            //foreach (object i in list1)
            //{
            //    Console.WriteLine(i);
            //}
            //for (int i = 0; i < list1.Count; i++)
            //{
            //    Console.WriteLine(list1[i]);
            //}
        }
    }
}
