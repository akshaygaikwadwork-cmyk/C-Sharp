Console.Write("Enter the amount in rupees: ");
int amount = int.Parse(Console.ReadLine());

int[] notes = { 2000, 500, 200, 100, 50, 20, 10, 5, 2, 1 };

Console.WriteLine($"Note breakdown for ₹{amount}:");

foreach (int note in notes)
{
    int count = amount / note;
    if (count > 0)
    {
        Console.WriteLine($"₹{note} x {count}");
        amount %= note;
    }
}