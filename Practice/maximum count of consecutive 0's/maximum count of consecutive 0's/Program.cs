int[] arr = { 1, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 1 };

int count = 0;
int maxCount = 0;
for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] == 0)
    {
        count++;
        if (count > maxCount)
        {
            maxCount = count;
        }
    }
    else
    {
        count = 0;
    }
}

Console.WriteLine($"Max Count 0's is {maxCount}");