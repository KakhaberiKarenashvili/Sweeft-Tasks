namespace Sweeft_Tasks;

public class Task1Palindrome
{
    public bool IsPalindrome(string text)
    {
        if (text.Length == 1)
        {
            return true;
        }
        for ( int i = 0; i < text.Length / 2; i++ )
        {
            if (text[i] != text[text.Length - i - 1])
            {
                return false;
            }
        }
        return true;
    }
}