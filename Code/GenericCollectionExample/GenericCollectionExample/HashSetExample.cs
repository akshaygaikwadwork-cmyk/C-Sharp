using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class HashSetExample
    {
        public HashSetExample()
        {
            HashSet<string> list = new HashSet<string>();
            {
                list.Add("Akshay");
                list.Add("Vinay");
                list.Add("Vinay");
                list.Add("Yogesh");
                list.Add("Yogesh");
                list.Add("Ram");
                list.Add("Rohit");
            }

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
