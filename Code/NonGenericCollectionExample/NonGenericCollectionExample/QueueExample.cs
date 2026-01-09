using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonGenericCollectionExample
{
    internal class QueueExample
    {
        public QueueExample()
        {
            {

                Queue NonGenericQueue = new Queue();

                NonGenericQueue.Enqueue("Mark");

                NonGenericQueue.Enqueue("Bill");

                NonGenericQueue.Enqueue("Xavier");

                NonGenericQueue.Enqueue("Michael");

                foreach (object o in NonGenericQueue)

                {

                    Console.WriteLine(o);

                }

            }
        }
    }
}
