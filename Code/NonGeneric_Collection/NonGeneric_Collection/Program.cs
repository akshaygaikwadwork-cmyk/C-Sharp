using System.Collections;

namespace NonGeneric_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList myList = new ArrayList();  // here we must add namespace- System.Collections


            myList.Add(1);
            myList.Add("Akshay");
            myList.Add(23.45);
            myList.Add(23.45);
            myList.Add('B');
            myList.Add(true);
            Console.WriteLine(myList.Capacity);
            myList.Add(false);

            foreach (object i in myList)
            {
                Console.Write(i + "\t");
            }

            //you can add item/values  in the middle of aaraylist
            Console.WriteLine();
            myList.Insert(2, "new");


            foreach (object i in myList)
            {
                Console.Write(i + "\t");
            }
            Console.WriteLine();
            myList.Remove(true); // itemvalue
            //OR
            //myList.RemoveAt(4); //itemIndexNumber

            foreach (object i in myList)
            {
                Console.Write(i + "\t");
            }

            //Note - it auttomatically capture the kength by item count length multiply with 2 ex - if you have 3 item then size is 4 then you add total 6 item then 4x2 8 size of the arraylist

        }
    }
}