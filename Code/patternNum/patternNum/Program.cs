int i, j, k;

for (i = 1; i <= 5; i++)
{
    for (j = 5; j > 1; j--)
    {
        if (j <= i)
        {
            Console.Write(j);
        }
        else
        {
            Console.Write(" ");
        }
    }
    for (k = 1; k <= i; k++)
    {
        Console.Write(k);
    }
    Console.WriteLine();
}
