using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NonGenericCollectionExample
{
    internal class ArrayListExample
    {
        public ArrayListExample()
        {
            ArrayList NonGenericArrayList = new ArrayList();

            string str = "text1, marker, apple";

            int x = 11;

            DateTime d = DateTime.Parse("2-Jan-1998");

            NonGenericArrayList.Add(str);

            NonGenericArrayList.Add(x);

            NonGenericArrayList.Add(d);

            foreach (object o in NonGenericArrayList)
            {
                Console.WriteLine(o);

            }
        }
    }
}
