namespace ArrayBaseQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 3, 3, 3, 4 };
            int[] fixedArray = FixArray(arr);
            Console.WriteLine("Output = {" + string.Join(", ", fixedArray) + "}");

            static int[] FixArray(int[] arr)
            {
                // Remove duplicates and sort the array
                arr = arr.Distinct().ToArray();
                Array.Sort(arr);

                // Find the missing number by making a complete sequence
                int max = arr.Max();
                int min = arr.Min();
                int[] completeSequence = Enumerable.Range(min, max + 1).ToArray();

                return completeSequence;
            }
        }
    }
}
