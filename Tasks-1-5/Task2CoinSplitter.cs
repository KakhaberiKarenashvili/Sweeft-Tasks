namespace Sweeft_Tasks;

public class Task2CoinSplitter
{
    public int MinSplit(int amount)
    {
        var coins = new List<int> {50,20,10,5,1};
        var count = 0;
    
        foreach (var coin in coins)
        {
            count += amount / coin;  
            amount %= coin;           
        }

        return count;
    }
}