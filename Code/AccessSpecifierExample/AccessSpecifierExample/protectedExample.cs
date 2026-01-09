namespace AccessSpecifierExample
{
    public class protectedExample
    {
        protected int bonus = 10000;

        protected void ShowBonus()
        {
            Console.WriteLine(bonus);
        }
    }

    public class protectedChaildClass : protectedExample
    {
        public void Display()
        {
            ShowBonus();   // Allowed
        }
    }
}
