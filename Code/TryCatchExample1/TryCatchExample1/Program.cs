namespace TryCatchExample1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //int b = 10;
            //int c = 0;
            //int d = b / c;
            //Console.WriteLine(d);

            try
            {

                int b = 10;
                int c = 0;
                int d = b / c;
                Console.WriteLine(d);
            }
            catch (Exception djnj)
            {
                Console.WriteLine(djnj.Message);
            }
            finally
            {
                //Console.WriteLine("This message comming from finally block");
            }


        }
    }
}
