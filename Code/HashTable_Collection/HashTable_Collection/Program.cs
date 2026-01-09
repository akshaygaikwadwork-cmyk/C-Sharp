using System.Collections;

namespace HashTable_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add("Id", 1);
            ht.Add("Name", "Akshay");
            ht.Add("Salary", 18000.78);
            ht.Add("Age", 23);
            ht.Add("Desgination", "Software Developer");
            ht.Add("Address", "Goregaon");
            ht.Add(100, false);

            Console.WriteLine(ht["Name"]); // CaseSensitive - key must be same capital/small format must be same as defined 
            Console.WriteLine(ht[100]); // Key it can be any datatype

            Hashtable ht2 = new Hashtable
            {
                {"Id",1},
                {"Name","Akshay"},
                {"Salary", 18000.78},
                {"Age", 23},
                {"Desgination", "Software Developer"},
                {"Address", "Goregaon"},
                {"Gender", "Male" },
                {"IsMarried", null }
            };

            Console.WriteLine("This is only HashTbale Keys List -");
            //Only HashTable Keys List -
            foreach (var keys_list in ht2.Keys)
            {
                Console.WriteLine(keys_list);
            }
            Console.WriteLine("\nThis is only HashTbale Values List -");

            //Only HasjTable Values List -
            foreach (var keys_list in ht2.Values)
            {
                Console.WriteLine(keys_list);
            }

            Console.WriteLine("\nThis is HashTbale Keys Value Pairs List -");


            //To get both key and values from Hastable  -
            foreach (var keys_list in ht2.Keys)
            {
                Console.WriteLine(keys_list + " : " + ht2[keys_list]);
            }

            ht2.Remove("Gender");


            Console.WriteLine("\nAfter Remove Gender This is HashTbale Keys Value Pairs List -");


            //To get both key and values from Hastable  -
            foreach (var keys_list in ht2.Keys)
            {
                Console.WriteLine(keys_list + " : " + ht2[keys_list]);
            }

            //Contains
            Console.WriteLine("\nThis is checking the is it Contains Gender key or not after remove from HashTable - " + ht2.Contains("Gender")); // return true if it exist else false
            //ContainsKey
            Console.WriteLine("This is checking the Name key exist or not in HashTable - " + ht2.ContainsKey("Name")); // return true if it exist else 
            //ContainsValue
            Console.WriteLine("This is checking the Akshay Value exist or not in HashTable - " + ht2.ContainsValue("Akshay")); // return true if it exist else false
            //GetHashCode
            Console.WriteLine("This is GetHashCode method " + "Akshay".GetHashCode());

            //Properties -

            //Count
            Console.WriteLine("\nThis is count of HashTable " + ht2.Count);
            //Keys
            Console.WriteLine("\nThis is keys of HashTable " + ht2.Keys);
            //Values
            Console.WriteLine("\nThis is values of HashTable " + ht2.Values);
        }
    }
}