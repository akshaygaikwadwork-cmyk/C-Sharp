using System.Collections;

namespace Stack_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack obj = new Stack();
            obj.Push(1);
            obj.Push(2);
            obj.Push(2);
            obj.Push(3);
            obj.Push(3);
            obj.Push("Akshay");
            obj.Push('A');
            obj.Push(35.44);
            obj.Push(true);
            obj.Push(5);

            //obj.Clear(); it will totally clear the stack elements

           foreach (var item in obj)
            {
                Console.WriteLine(item);
            }
           
            //Count
            Console.WriteLine("\nThis is count of element in Stack: "+ obj.Count);

            //Peek
            Console.WriteLine(obj.Peek()); // it will return top of stack element value

            //Pop
            obj.Pop(); // it will also remove top of stack element value

            //Contains
            Console.WriteLine(obj.Contains(1)); // it will return true if exist else false
        }
    }
}