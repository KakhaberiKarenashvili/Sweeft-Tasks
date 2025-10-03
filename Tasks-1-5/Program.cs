using Sweeft_Tasks;

var task1 = new Task1Palindrome();
var task2 = new Task2CoinSplitter();
var task3 = new Task3ArrayAnalyzer();
var task4 = new Task4ParenthesesValidator();

Console.WriteLine(task1.IsPalindrome("racecar"));
Console.WriteLine(task2.MinSplit(73));
Console.WriteLine(task3.NotContains(new int[] { 1, 3, 6, 4, 1, 2 }));

var text = "())(()";
Console.WriteLine(task4.IsProperly(text));



