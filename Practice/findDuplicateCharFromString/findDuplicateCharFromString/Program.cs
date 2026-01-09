//string name = "Akshay";

//Dictionary<char, int> dic = new Dictionary<char, int>();

//foreach (char c in name.ToLower())
//{
//    if (dic.ContainsKey(c))
//    {
//        dic[c]++;
//    }
//    else
//    {
//        dic[c] = 1;
//    }
//}

string name = "Akshay";

Dictionary<char, int> dic = new Dictionary<char, int>();

for (int i = 0; i < name.Length; i++)
{
    char c = name.ToLower()[i];
    if (dic.ContainsKey(c))
    {
        dic[c]++;
    }
    else
    {
        dic[c] = 1;
    }
}

foreach (KeyValuePair<char, int> entry in dic)
{
    if(entry.Value > 1)
    {
        Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value} ");
    }
}

"Akshay".ToLower()
    .GroupBy(c => c)
    .Where(g => g.Count() > 1)
    .ToList()
    .ForEach(g => Console.WriteLine($"Key: {g.Key}, Value: {g.Count()}"));
