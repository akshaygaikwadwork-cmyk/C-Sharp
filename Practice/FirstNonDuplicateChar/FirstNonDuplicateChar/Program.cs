string name = "swiss";
Dictionary<char, int> dic = new Dictionary<char, int>();

foreach (char c in name)
{
    if (dic.ContainsKey(c))
    {
        dic[c]++;
    }
    else
    {
        dic[c] = 1;
    }
}

foreach(var (Key, Value) in dic)
{
    if (Value == 1)
    {
        Console.WriteLine($"First non-duplicate character: {Key}");
        break;
    }
}

dynamic a = 8;
a = "dfk";
Console.WriteLine(a);