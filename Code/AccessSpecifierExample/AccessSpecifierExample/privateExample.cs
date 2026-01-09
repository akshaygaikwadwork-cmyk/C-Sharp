namespace AccessSpecifierExample
{
    public class privateExample
    {
        private int salary = 50000;

        private void CalculateTax()
        {
            Console.WriteLine("Tax calculated");
        }
        public privateExample()
        {
            Console.WriteLine("\n------Private Constructor called ----\n");
        }
    }
}
