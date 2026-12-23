//1
Console.Write("Enter num from 1 to 100: ");
string input = Console.ReadLine();

if (!int.TryParse(input, out int number) || number < 1 || number > 100)
{
    Console.WriteLine("Must be a number from 1 to 100");
    return;
}

if (number % 3 == 0 && number % 5 == 0)
{
    Console.WriteLine("Fizz Buzz");
}
else if (number % 3 == 0)
{
    Console.WriteLine("Fizz");
}
else if (number % 5 == 0)
{
    Console.WriteLine("Buzz");
}
else
{
    Console.WriteLine(number);
}
