using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace GenericCollectionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            


            while (true)
            {
                Console.WriteLine("To View Generic List Example select belows number : - ");
                Console.WriteLine(" 1. Stack \n 2. Queue \n 3. Hashset \n 4. SortedList \n 5. List \n 6. Dictionary \n 7. SortedSet \n 8. SortedDictionary \n 9. LinekedList");
                Console.WriteLine("Please select choice : ");
                int choice = 0;
                choice = Convert.ToInt32(Console.ReadLine());


                switch (choice)
                {
                    case 1:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic Stack Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            StackExample stackObj = new StackExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic Stack time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 2:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic Queue Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            QueueExample queueObj = new QueueExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic Queue time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 3:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic HashSet Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            HashSetExample hashSetObj = new HashSetExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic HashSet time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 4:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic SortedList Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            SortedListExample sortListObj = new SortedListExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic SortedList time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 5:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic List Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            ListExample listObj = new ListExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic List time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 6:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic DictionaryList Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            DictionaryExample DictListObj = new DictionaryExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic DictionaryList time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 7:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic SortedSet Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            SortedSetExample SortSetObj = new SortedSetExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic SortedSet time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 8:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic SortedDictionary Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            SortedDictionaryExample SortDicObj = new SortedDictionaryExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic SortedDictionary time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }

                    case 9:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Generic LinkedList Example - ");
                            Console.WriteLine();
                            var stWatch = Stopwatch.StartNew();
                            LinkedListExample LLObj = new LinkedListExample();
                            stWatch.Stop();
                            Console.WriteLine("----------------------------------------------------------------------");
                            Console.WriteLine("Generic LinkedList time => " + stWatch.Elapsed.TotalMilliseconds.ToString());
                            Console.WriteLine("----------------------------------------------------------------------");
                            break;
                        }
                    default:
                        Console.WriteLine("Wrong Choice");
                        break;
                }
                Console.WriteLine("Do you want to run again Y/N");
                string choice2 = Console.ReadLine().ToLower();
                if (choice2 == "y" || choice2 == "yes")
                {
                    continue;
                }
                else
                {
                    break;
                }
            }
        }
    }
}
