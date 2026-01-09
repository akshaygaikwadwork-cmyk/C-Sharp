using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodExamples
{
    internal static class Calculator
    {
        static int  a = 10, b = 5;

        public static int Add(int a = 0, int b = 0)
        {
            return a + b;
        }




        public static void display()
        {
        Console.WriteLine("value of a"+ a);
        }
    }
}
