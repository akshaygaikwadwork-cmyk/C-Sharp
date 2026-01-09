using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class SortedListExample
    {
        public SortedListExample()
        {
            SortedList<string, string> sortListObj = new SortedList<string, string>()
            {
                { "Name","Akshay" },
                //{ "Name","Akshay" }, // not allow duplicate key
                { "Age","21" },
                { "Designation","Software Developer" }
            };

            SortedList<string, string> sortListObj2 = new SortedList<string, string>();
            sortListObj2.Add("Name", "Akshay");
            //OR
            sortListObj2["Age"] = "21";

            foreach (var item in sortListObj)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }
            //OR
            //foreach(KeyValuePair<string, string> item in sortListObj)
            //{
            //    Console.WriteLine(item.Key + " : " + item.Value);
            //}

        }
    }
}
