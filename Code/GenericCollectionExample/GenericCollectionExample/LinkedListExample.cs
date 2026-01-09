using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class LinkedListExample
    {
        public LinkedListExample()
        {
            LinkedList<string> list = new LinkedList<string>();
            {
                list.AddFirst("FirstNode");
                list.AddFirst("FirstNode");
                list.AddFirst("SecondNode");
                list.AddLast("LastFirstNode");
                list.AddLast("B");
                list.AddLast("A");
                list.AddLast("A");
                list.AddLast("LastFirstNode");
                list.AddLast("LastSecondNode1");
            }
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
