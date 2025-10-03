namespace Sweeft_Tasks;

public class Task4ParenthesesValidator
{
    public bool IsProperly(string sequence)
    {
        var stack = new Stack<char>();

        foreach (var symbol in sequence)
        {
            if (symbol == '(')
            {
                stack.Push(symbol);
            }

            else if (symbol == ')')
            {
                if (stack.Count == 0)
                    return false;

                stack.Pop();
            }
        }
        return true;
    }
}