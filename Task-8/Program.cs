// See https://aka.ms/new-console-template for more information

using Task_8;

var generator = new CountryDataGenerator();
 await generator.GenerateCountryDataFiles();

Console.WriteLine("Country files generated!");