using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionExample
{
    internal class StackExample
    {
        public StackExample()
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("Akshay");
            stack.Push("Sai Pallavi");
            stack.Push("Sai Pallavi");
            stack.Push("Vivek");
            stack.Push("Vivek");
            stack.Push("Vivek");
            stack.Push("Ganesh");
            stack.Push("Hrithik Roshan");
            stack.Push("Allu Arjun");

            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            string[] arr = stack.ToArray();

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }

            Console.WriteLine();
            Stack<string> stackList = new Stack<string>();
            {
                stackList.Push("FirstInsert");
                stackList.Push("SecondInsert");
                stackList.Push("ThirdInsert");
                stackList.Push("FourthInsert");
                stackList.Push("FifthInsert");
            }

            foreach (var item in stackList)
            {
                Console.WriteLine(item);
            }
        }
    }
}
