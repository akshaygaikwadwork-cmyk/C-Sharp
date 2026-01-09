using System.Collections;

namespace ArrayLitPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var arrList = new ArrayList();
            arrList.Add(1);
            arrList.Add(2);
            arrList.Add(3);

            var arrList2 = new ArrayList()
            {
                1, "Akshay", 67.89, true, null, 'A'
            };

            for (int i = 0; i < arrList.Count; i++)
            {
                Console.WriteLine(arrList[i]);
            }
            for (int i = 0; i < arrList2.Count; i++)
            {
                Console.WriteLine(arrList2[i]);
            }
        }
    }
}
