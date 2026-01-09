using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonClass
{
    public sealed class SingletonClass
    {
        private static int counter = 0;
        private static SingletonClass instance = null;
        public static SingletonClass GetInstance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SingletonClass();
                }
                return instance;
            }
        }
        //public SingletonClass()
        //{
        //    counter++;
        //    Console.WriteLine("Counter Value " + counter.ToString());
        //}

        private SingletonClass()
        {
            counter++;
            Console.WriteLine("Counter Value " + counter.ToString());
        }

        public void PrintDetails(string message)
        {
            Console.WriteLine(message);
        }

    }
}
