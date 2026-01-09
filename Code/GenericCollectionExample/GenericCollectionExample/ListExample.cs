using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class ListExample
    {
        public ListExample()
        {
            List<string> list = new List<string>()
            {
                //{ "abc" },{"def"},
                //OR
                "Banana",
                "Banana",
                "Apple",
                "Banana",
                "Mango",
                "Cherry",
                "Grapes"
            };

            List<string> list2 = new List<string>();

            list2.Add("Hey");
            list2.Add("Hi");
            list2.Add("Hi");
            list2.Add("Hi");
            list2.Add("Bye");
            list2.Add("Ok");

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

        }
    }
}
