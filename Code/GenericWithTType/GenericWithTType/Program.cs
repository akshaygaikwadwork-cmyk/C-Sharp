namespace GenericWithTType
{
    internal class Program
    {
        public static string GetNextName(ref int id)
        {
            id = 78;
            string returnText = "Next-" + id.ToString();
            id += 1;
            return returnText;
        }

        public static string GetNextName1(out int id)
        {
            id = 56;
            string returnText = "Next-" + id.ToString();
            id += 1;
            return returnText;
        }
        static void Main(string[] args)
        {
            int i = 67;
            Console.WriteLine("Previous value of integer i:" + i.ToString());
            string test = GetNextName(ref i);
            Console.WriteLine("After value of integer i:" + i.ToString());

            //string test1 = GetNextName1(out i);
            //Console.WriteLine("Current value of integer i:" + i.ToString());

            //StudentGeneric<string> student = new StudentGeneric<string>();
            //student.id = "ok";

            //Console.WriteLine(student.method1());

            //StudentGeneric<int> student1 = new StudentGeneric<int>();
            //student1.id = 234;

            //Console.WriteLine(student1.method1());

            //KeyValuePairClas<string, string> keyValuePair = new KeyValuePairClas<string, string>();
            //keyValuePair.Key = "key";
            //keyValuePair.Value = "value";

            //Console.WriteLine(keyValuePair.method1());

            //KeyValuePairClas<int, string> keyValuePair1 = new KeyValuePairClas<int, string>();
            //keyValuePair1.Key = 3;
            //keyValuePair1.Value = "value";

            //Console.WriteLine(keyValuePair1.method1());
        }
    }
}
