namespace Sweeft_Tasks;

public class Task3ArrayAnalyzer
{
    public int NotContains(int[] array)
    {
        var numbers = new Dictionary<int, int>();
        var maxNumber = array.Max();

        foreach (var number in array)
        {
            if (numbers.ContainsKey(number))
            {
                numbers[number]++;
            }
            else
            {
                numbers.Add(number, 1);
            }
        }

        for(var i = 1; i < maxNumber; i++)
        {
            if (!numbers.ContainsKey(i))
            {
                return i;
            }
        }

        return -1;
    }
}