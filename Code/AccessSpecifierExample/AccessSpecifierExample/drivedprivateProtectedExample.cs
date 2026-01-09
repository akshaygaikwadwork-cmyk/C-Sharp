namespace AccessSpecifierExample
{
    public class drivedprivateProtectedExample : privateprotectedExample
    {
        void Display()
        {
            confidential = 200; // Allowed
            Console.WriteLine(confidential);
        }
    }
}
