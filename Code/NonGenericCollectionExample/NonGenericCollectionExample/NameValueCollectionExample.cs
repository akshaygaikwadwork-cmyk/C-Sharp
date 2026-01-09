using System;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonGenericCollectionExample
{
    internal class NameValueCollectionExample
    {
        public NameValueCollectionExample()
        {
            NameValueCollection obj = new NameValueCollection();
            obj.Add("Name", "Akshay");
            obj.Add("Name", "Akshay");
            obj.Add("Age", "21");
            obj.Add("City", "Mumbai");

            var items = obj.AllKeys.SelectMany(obj.GetValues, (k, v) => new { key = k, value = v });
            foreach (var item1 in items)
            {
                Console.WriteLine(item1.key + " : " + item1.value);
            }
            //OR
            //foreach (string key in obj)
            //{
            //    Console.WriteLine("{0} {1}", key, obj[key]);
            //}

        }
    }
}
