int[] arr = {-1, 2, -3, 4, 5, -2, 3, -4, 1, 0};

for(int i =0; i< arr.Length; i++)
{
    for(int j = i + 1; j < arr.Length; j++)
    {
        if(arr[i] + arr[j] == 0)
        {
            Console.WriteLine($"Pair found: {arr[i]}, {arr[j]}");
        }
    }
}