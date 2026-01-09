using System.Diagnostics;

namespace NonGenericCollectionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("To View Generic List Example select belows number : - ");
            Console.WriteLine(" 1. ArrayList \n 2. HashTable \n 3. SortedList \n 4. Stack \n 5. Queue \n 6. BitArray \n 7. Name Value collection");
            Console.WriteLine("Please select choice : ");

            int choice = 0;
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic ArrayList Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        ArrayListExample arrListObj = new ArrayListExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic ArrayList time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }

                case 2:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic HashTable Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        HashTableExample hashTblObj = new HashTableExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic HashTable time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }

                case 3:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic Sorted List Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        SortedListExample sortListObj = new SortedListExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic Sorted List time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }

                case 4:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic Stack Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        StackExample stackObj = new StackExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic Stack time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }

                case 5:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic Queue Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        QueueExample queueObj = new QueueExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic Queue time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }

                case 6:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic BitArray Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        BitArrayExample bitArrObj = new BitArrayExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic BitArray time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }

                case 7:
                    {
                        Console.WriteLine();
                        Console.WriteLine("Non-Generic NameValueCollection Example - ");
                        Console.WriteLine();
                        var stWatch = Stopwatch.StartNew();
                        NameValueCollectionExample NameValCollObj = new NameValueCollectionExample();
                        stWatch.Stop();
                        Console.WriteLine("----------------------------------------------------------------------");
                        Console.WriteLine("Non-Generic NameValueCollection time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                        Console.WriteLine("----------------------------------------------------------------------");
                        break;
                    }
                default:
                    Console.WriteLine("Wrong Choice");
                    break;
            }
        }
    }
}
