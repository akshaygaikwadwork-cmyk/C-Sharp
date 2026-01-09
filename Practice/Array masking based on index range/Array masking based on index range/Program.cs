int[] arr = { 1, 4, 6, 7, 8, 8 };
int s1 = 2;
int count = arr.Length - s1;

for (int i = 0; i < arr.Length; i++)
{
    if (i >= s1 && i < count)
    {
        // Keep the value
        continue;
    }
    arr[i] = -1;
}

// Output: {-1, -1, 6, 7, -1, -1}
Console.WriteLine(string.Join(", ", arr));
