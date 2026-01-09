int n = 3;
var result = GenerateParentheses(n);
Console.WriteLine("[\"" + string.Join("\", \"", result) + "\"]");

static List<string> GenerateParentheses(int n)
{
    var result = new List<string>();
    var stack = new Stack<(string current, int open, int close)>();

    // Start with an empty string and zero open/close brackets
    stack.Push(("", 0, 0));

    while (stack.Count > 0)
    {
        var (current, open, close) = stack.Pop();

        // If the current string has reached the full length, add to result
        if (current.Length == n * 2)
        {
            result.Add(current);
            continue;
        }

        // If we can still add an open bracket
        if (open < n)
            stack.Push((current + "(", open + 1, close));

        // If we can add a closing bracket (only if it won't unbalance)
        if (close < open)
            stack.Push((current + ")", open, close + 1));
    }

    return result;
}