namespace Indexsers_Example
{

    public class indexers_class
    {
        private int[] age = new int[5];

        public int this[int index]
        {
            set
            {
                if (index >= 0 && index < age.Length)
                {
                    if (value > 0)
                    {
                        age[index] = value;
                    }
                    else
                    {
                        Console.WriteLine("Value is invalid");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid index");
                }
            }
            get
            {
                return age[index];
            }
        }

        public int this[int index, int i]
        {
            set
            {
                age[index] = value + i;
            }

            get
            {
                return age[index];
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            indexers_class obj = new indexers_class();
            obj[0,1] = 10;
            Console.WriteLine(obj[0]);
        }
    }
}