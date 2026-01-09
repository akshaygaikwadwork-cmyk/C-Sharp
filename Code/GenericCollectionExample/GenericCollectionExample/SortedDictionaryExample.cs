using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class SortedDictionaryExample
    {
        public SortedDictionaryExample()
        {
            SortedDictionary<string, string> sortDictList = new SortedDictionary<string, string>();
            {
                sortDictList.Add("Name", "Akshay");
                sortDictList.Add("Age", "34");
                sortDictList.Add("Address", "Mira Road");
            }
            foreach (var item in sortDictList) // OR foreach(KeyValuePair<string, string> item in sortDictList)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }
        }
    }
}
