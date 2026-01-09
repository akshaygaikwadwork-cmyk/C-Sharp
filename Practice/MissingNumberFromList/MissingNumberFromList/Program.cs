int[] arr = { 9, 1, 2, 5, 6, 4 };

// Find min & max manually
int min = arr[0], max = arr[0];
for (int i = 1; i < arr.Length; i++)
{
    if (arr[i] < min) min = arr[i];
    if (arr[i] > max) max = arr[i];
}

// Find and print missing numbers
Console.Write("Missing Numbers: ");
for (int i = min; i <= max; i++)
{
    bool found = false;
    for (int j = 0; j < arr.Length; j++)
    {
        if (arr[j] == i)
        {
            found = true;
            break;
        }
    }
    if (!found)
    {
        Console.Write(i + " ");
    }
}