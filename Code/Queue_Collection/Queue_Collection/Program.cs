using System.Collections;

namespace Queue_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue obj = new Queue();
            obj.Enqueue(1);
            obj.Enqueue(2);
            obj.Enqueue("Akshay");
            obj.Enqueue(43.23);
            obj.Enqueue('V');
            obj.Enqueue(null);
            obj.Enqueue(true);

            foreach (var item in obj)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("removed: "+obj.Dequeue());
            Console.WriteLine("Peek: "+obj.Peek());
            Console.WriteLine("Contains: "+obj.Contains('V')); // Case  Sensitive
            Console.WriteLine();
            foreach (var item in obj)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine(obj.Count);
        }
    }
}