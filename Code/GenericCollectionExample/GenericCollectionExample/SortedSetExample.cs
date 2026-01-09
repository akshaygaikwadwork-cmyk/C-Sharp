using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class SortedSetExample
    {
        public SortedSetExample()
        {
            SortedSet<string> list = new SortedSet<string>();
            list.Add("C");
            list.Add("B");
            list.Add("A");
            list.Add("A");
            list.Add("D");
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
