using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class DictionaryExample
    {
        public DictionaryExample()
        {
            Dictionary<int, string> dic = new Dictionary<int, string>()
            {
                //{1,"Akshay"},{2,"Pankaj"}
                //OR
                //dic[34] = "Akshay"
            };
            dic.Add(34, "Akshay");
            dic.Add(2, "Vinay");
            dic.Add(12, "Pankaj");
            dic.Add(13, "Pranit");//Duplicate key not worked



            foreach (var item in dic)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            //foreach(KeyValuePair<int, string> item in dic)
            //{
            //    Console.WriteLine(item.Key + " : " + item.Value);
            //}
        }
    }
}
