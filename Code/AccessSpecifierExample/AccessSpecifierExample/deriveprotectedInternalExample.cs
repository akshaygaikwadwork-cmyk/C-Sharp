namespace AccessSpecifierExample
{
    public class deriveprotectedInternalExample : protectedInternalExample
    {
        void Display()
        {
            score = 90; // Allowed
            Console.WriteLine(score);
        }
    }
}
