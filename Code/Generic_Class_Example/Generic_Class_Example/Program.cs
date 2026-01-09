using System.Runtime.CompilerServices;

namespace Generic_Class_Example
{

    public class withoutGenClass
    {
        // -------------------------------- START Without Generic Class -----------------------------------------------
        public static void loop(int[] userValue)
        {
            for (int i = 0; i < userValue.Length; i++)
            {
                Console.WriteLine(userValue[i]);
            }
        }

        //Method overloading
        public static void loop(string[] userValue)
        {
            for (int i = 0; i < userValue.Length; i++)
            {
                Console.WriteLine(userValue[i]);
            }
        }
        // -------------------------------- END Without Generic Class -----------------------------------------------

        public static void withGenricMeth<T>(T[] values)
        {
            for(int i = 0;i < values.Length;i++)
            {
                Console.WriteLine(values[i]);
            }
        }

        public static bool check<T>(T val1, T val2)
        {
            bool c = val1.Equals(val2);
            return c;
        }
    }


    class Example<T>
    {
        T box;

        public T ex
        {
            set
            {
                this.box = value;
            }
            get
            {
                return this.box;
            }
        }
         
        //28
        //8 
        //4
        //16

        //public Example(T b)
        //{
        //    this.box = b;
        //}

        public T getBox()
        {
            return this.box;
        }



    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Example<int> e = new Example<int>(34);
            //Example<string> e1 = new Example<string>("Akshay");
            //Example<char> e2 = new Example<char>('A');

            Example<int> e3 = new Example<int>();
            Example<string> e4 = new Example<string>();
            e3.ex = 45;
            e4.ex = "Akshay";
            Console.WriteLine(e3.ex);
            Console.WriteLine(e4.ex);

            //Console.WriteLine(e.getBox());
            //Console.WriteLine(e1.getBox());
            //Console.WriteLine(e2.getBox());

            // -------------------------------- START Without Generic Class -----------------------------------------------

            int[] number = new int[3];
            number[0] = 1;
            number[1] = 2;
            number[2] = 3;

            withoutGenClass.loop(number);


            string[] name = new string[3];
            name[0] = "Akshay";
            name[1] = "Hanmant";
            name[2] = "Gaikwad";

            withoutGenClass.loop(name);

            //Note - here we are created two different method for different data type so we need more method as per data type requirement so best way is generic following example see

            // -------------------------------- END Without Generic Class -----------------------------------------------

            Console.WriteLine("\n---------------The following values are from generic method-----------------");

            int[] number2 = { 10, 30, 404, 40 };

            string[] name2 = { "Akshay", "Vivek", "Ganesh", "Mahesh"};

            double[] number3 = { 234.345, 242345.2352, 225.232 };

            Console.WriteLine(withoutGenClass.check(56, 78));
            Console.WriteLine(withoutGenClass.check(56, 56));
            Console.WriteLine(withoutGenClass.check(5.6, 7.8));
            Console.WriteLine(withoutGenClass.check("Akshay", "AkSHay"));
            Console.WriteLine(withoutGenClass.check('V+', 'V'));


            withoutGenClass.withGenricMeth(number2);
            withoutGenClass.withGenricMeth(name2);
            withoutGenClass.withGenricMeth(number3);

        }
    }
}