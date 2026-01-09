using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class QueueExample
    {
        public QueueExample() 
        { 
            Queue<int> queue = new Queue<int>();
            {
                queue.Enqueue(1);
                queue.Enqueue(2);
                queue.Enqueue(3);
                queue.Enqueue(3);
                queue.Enqueue(3);
                queue.Enqueue(4);
                queue.Enqueue(5);
            }

            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Queue<string> QueueList = new Queue<string>();
            {
                QueueList.Enqueue("FirstInsert");
                QueueList.Enqueue("SecondInsert");
                QueueList.Enqueue("ThirdInsert");
                QueueList.Enqueue("FourthInsert");
                QueueList.Enqueue("FifthInsert");
            }

            foreach (var item in QueueList)
            {
                Console.WriteLine(item);
            }
        }
    }
}
