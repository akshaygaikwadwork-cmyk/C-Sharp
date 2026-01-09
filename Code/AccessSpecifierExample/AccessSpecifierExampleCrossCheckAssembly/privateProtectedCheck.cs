using AccessSpecifierExample;

namespace AccessSpecifierExampleCrossCheckAssembly
{
    public class privateProtectedCheck : privateprotectedExample
    {
        void Display()
        {
            // confidential = 150; // Not Allowed
            // Console.WriteLine(confidential);
        }
    }
}
