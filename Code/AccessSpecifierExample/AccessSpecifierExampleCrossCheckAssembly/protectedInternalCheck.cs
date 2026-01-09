using AccessSpecifierExample;

namespace AccessSpecifierExampleCrossCheckAssembly
{
    public class protectedInternalCheck : protectedInternalExample
    {
        void Display()
        {
            score = 95;   // Allowed
            Console.WriteLine(score);
        }
    }
}
